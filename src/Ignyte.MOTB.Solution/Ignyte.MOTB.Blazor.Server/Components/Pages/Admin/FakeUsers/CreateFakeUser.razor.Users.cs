using System.Diagnostics;
using System.Linq;
using System.Threading;

using Ignyte.MOTB.BusinessLayer.FakeUsers;
using Ignyte.MOTB.DataAccess.FakeUsers.Query;
using Ignyte.MOTB.DataAccess.Users;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using Ignyte.MOTB.Blazor.Server.Services;
using Telerik.Blazor.Components.Common.Grid.Rows;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers;

public partial class CreateFakeUser
{
    #region Users

    /// <summary>
    /// Creates a batch of fake users in a paginated manner with OpenAI profile generation.
    /// Fetches fake user templates, generates AI-enhanced profiles, and creates actual users.
    /// </summary>
    /// <param name="pageSize">The number of fake users to create in this batch (configurable via appsettings).</param>
    /// <param name="customerRoleId">The unique identifier of the customer role to assign to created users.</param>
    /// <param name="stopwatch">The stopwatch instance measuring elapsed time for user creation phase (not used in current implementation).</param>
    /// <param name="totalCreated">The total number of fake users created so far across all batches.</param>
    /// <param name="rnd">Random instance for generating date offsets and other randomized values.</param>
    /// <returns>The updated total number of fake users created after processing this batch.</returns>
    /// <remarks>
    /// Process flow:
    /// 1. Fetches paginated list of fake user templates from the data portal
    /// 2. Waits for model initialization with 10-second timeout
    /// 3. Calculates remaining users to create and limits current batch
    /// 4. Requests OpenAI batch profile generation with tournament team names
    /// 5. Creates users one-by-one with AI profiles or fallback to template data
    /// 6. Updates progress bar and UI state
    ///
    /// OpenAI Integration:
    /// - Sends batch request for all users in current page
    /// - Provides available team names for realistic favorite_team selection
    /// - Falls back to template data if AI generation fails
    /// - Stores persona context (name, city, summary, favorite team) for later use in entries
    /// </remarks>
    private async Task<int> CreateUsersPaged(int pageSize, Guid customerRoleId, Stopwatch stopwatch, int totalCreated, Random rnd)
    {
        var fakeUserListQueryPageObject = new FakeUserListQueryPageObject
        {
            Skip = totalCreated,
            Take = pageSize
        };

        var batchStopwatch = Stopwatch.StartNew();

        var jsonData = JsonConvert.SerializeObject(fakeUserListQueryPageObject);
        await vmFakeUserList.RefreshAsync(() => fakeUserListPortal.FetchAsync(jsonData, string.Empty));

        var timeout = TimeSpan.FromSeconds(10);
        var stopwatchModel = Stopwatch.StartNew();

        while (vmFakeUserList.Model == null)
        {
            if (stopwatchModel.Elapsed > timeout)
            {
                Logger.LogError("The vmFakeUserList did not initialize within the expected time frame.");
                stopwatchModel.Stop();
                return totalCreated;
            }

            await Task.Delay(50);
        }

        if (vmFakeUserList.Model == null || !vmFakeUserList.Model.Any())
        {
            await InvokeAsync(StateHasChanged);
            return totalCreated;
        }

        var remainingToCreate = (_numberOfFakeUsersToAdd + _existingFakeUsersCount) - totalCreated;
        if (remainingToCreate <= 0)
        {
            await InvokeAsync(StateHasChanged);
            return totalCreated;
        }

        var currentBatch = vmFakeUserList.Model
            .Take(Math.Min(remainingToCreate, vmFakeUserList.Model.Count))
            .ToList();

        GeneratedFakeUserProfile?[] generatedProfiles = [];
        if (currentBatch.Count > 0)
        {
            try
            {
                // Extract team names from tournament for AI to use in favorite_team selection
                var availableTeamNames = TournamentToTeams
                    .Where(t => !string.IsNullOrWhiteSpace(t.TeamName))
                    .Select(t => t.TeamName)
                    .ToList();

                var aiEnabled = OpenAiSettingsOptions?.Value?.Enabled ?? false;
                Logger.LogInformation("[CreateFakeUser.Users] Requesting OpenAI generation for {Count} user profiles. AI enabled: {AIEnabled}, Service type: {ServiceType}, Available teams: {TeamCount}",
                    currentBatch.Count, aiEnabled, OpenAiGenerator.GetType().Name, availableTeamNames.Count);

                if (!aiEnabled)
                {
                    Logger.LogWarning("[CreateFakeUser.Users] AI is DISABLED in settings. All {Count} users will use template fallback data.", currentBatch.Count);
                }

                // FIRST ATTEMPT - Generate without exclusions
                var firstAttempt = await OpenAiGenerator.TryGenerateUserProfilesAsync(
                    currentBatch,
                    availableTeamNames,
                    excludedUsernames: null,  // No exclusions on first try
                    excludedEmails: null);

                // Convert to mutable array so we can update indices during retry
                generatedProfiles = firstAttempt.ToArray();

                Logger.LogInformation("[CreateFakeUser.Users] Received {ResultCount} user profiles from OpenAI for {RequestCount} requests.", generatedProfiles.Length, currentBatch.Count);

                var nullProfiles = generatedProfiles.Count(p => p == null);
                if (nullProfiles > 0)
                {
                    Logger.LogWarning("[CreateFakeUser.Users] {NullCount}/{TotalCount} profiles returned as NULL from OpenAI - these users will use template fallback data.",
                        nullProfiles, generatedProfiles.Length);
                }

                // VALIDATION - Check for duplicates against existing database names
                var duplicateUsernames = new List<string>();
                var duplicateEmails = new List<string>();
                var retryIndices = new List<int>();

                for (var i = 0; i < generatedProfiles.Length; i++)
                {
                    var profile = generatedProfiles[i];
                    if (profile == null) continue;

                    var hasDuplicate = false;

                    // Check username against existing + already generated in this session
                    if (!string.IsNullOrWhiteSpace(profile.Username))
                    {
                        if (_existingUsernames.Contains(profile.Username))
                        {
                            Logger.LogWarning("[DuplicatePrevention] Duplicate username detected: {Username}", profile.Username);
                            duplicateUsernames.Add(profile.Username);
                            hasDuplicate = true;
                        }
                        else
                        {
                            // Add to session tracking to prevent duplicates within same batch
                            _existingUsernames.Add(profile.Username);
                        }
                    }

                    // Check email against existing + already generated in this session
                    if (!string.IsNullOrWhiteSpace(profile.Email))
                    {
                        if (_existingEmails.Contains(profile.Email))
                        {
                            Logger.LogWarning("[DuplicatePrevention] Duplicate email detected: {Email}", profile.Email);
                            duplicateEmails.Add(profile.Email);
                            hasDuplicate = true;
                        }
                        else
                        {
                            _existingEmails.Add(profile.Email);
                        }
                    }

                    if (hasDuplicate)
                    {
                        retryIndices.Add(i);
                    }
                }

                // RETRY - Only for duplicates with small exclusion list
                if (retryIndices.Count > 0)
                {
                    Logger.LogWarning("[DuplicatePrevention] Found {Count} duplicate user profiles. Retrying with exclusions...", retryIndices.Count);

                    var retryTemplates = retryIndices.Select(i => currentBatch[i]).ToList();

                    var retryProfiles = await OpenAiGenerator.TryGenerateUserProfilesAsync(
                        retryTemplates,
                        availableTeamNames,
                        excludedUsernames: duplicateUsernames,  // Exclude the duplicates found
                        excludedEmails: duplicateEmails);

                    // Replace duplicates with retry results
                    for (var i = 0; i < retryIndices.Count; i++)
                    {
                        var retryProfile = retryProfiles.Count > i ? retryProfiles[i] : null;

                        if (retryProfile != null)
                        {
                            // FALLBACK - If retry still produces duplicates, add timestamp suffix
                            var finalUsername = retryProfile.Username;
                            var finalEmail = retryProfile.Email;

                            if (!string.IsNullOrWhiteSpace(retryProfile.Username) && _existingUsernames.Contains(retryProfile.Username))
                            {
                                Logger.LogWarning("[DuplicatePrevention] Retry still produced duplicate username: {Username}. Applying timestamp suffix fallback.", retryProfile.Username);
                                finalUsername = $"{retryProfile.Username}.{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
                            }

                            if (!string.IsNullOrWhiteSpace(retryProfile.Email) && _existingEmails.Contains(retryProfile.Email))
                            {
                                Logger.LogWarning("[DuplicatePrevention] Retry still produced duplicate email: {Email}. Applying timestamp suffix fallback.", retryProfile.Email);
                                var emailParts = retryProfile.Email.Split('@');
                                if (emailParts.Length == 2)
                                {
                                    finalEmail = $"{emailParts[0]}.{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}@{emailParts[1]}";
                                }
                            }

                            // Create updated profile with fallback values if needed
                            if (finalUsername != retryProfile.Username || finalEmail != retryProfile.Email)
                            {
                                retryProfile = retryProfile with { Username = finalUsername, Email = finalEmail };
                            }

                            // Add final validated names to tracking HashSets
                            if (!string.IsNullOrWhiteSpace(finalUsername)) _existingUsernames.Add(finalUsername);
                            if (!string.IsNullOrWhiteSpace(finalEmail)) _existingEmails.Add(finalEmail);

                            generatedProfiles[retryIndices[i]] = retryProfile;
                        }
                    }

                    Logger.LogInformation("[DuplicatePrevention] Retry complete. {Count} user profiles regenerated.", retryIndices.Count);
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex, "[CreateFakeUser.Users] OpenAI persona batch generation FAILED for {BatchCount} users. All users in this batch will use template fallback data. Error: {ErrorMessage}",
                    currentBatch.Count, ex.Message);
            }
        }

        var targetTotal = _numberOfFakeUsersToAdd + _existingFakeUsersCount;
        for (var index = 0; index < currentBatch.Count && totalCreated < targetTotal; index++)
        {
            var fakeUser = currentBatch[index];
            var generatedProfile = generatedProfiles.Length > index ? generatedProfiles[index] : null;

            await CreateNewUserAsync(customerRoleId, fakeUser, rnd, generatedProfile);
            totalCreated++;
            _progressValueUsers += _progressStepUsers;
        }

        await InvokeAsync(StateHasChanged);

        batchStopwatch.Stop();
        Logger.LogInformation("[CreateFakeUser.Users] Batch complete. Created {Created} users in {ElapsedMs}ms. Total so far: {TotalCreated}/{Target}",
            currentBatch.Count, batchStopwatch.ElapsedMilliseconds, totalCreated, _numberOfFakeUsersToAdd + _existingFakeUsersCount);

        return totalCreated;
    }


    /// <summary>
    /// Creates a new fake user with AI-generated profile data and realistic date randomization.
    /// Merges template data with OpenAI-generated persona to create enriched user profiles.
    /// </summary>
    /// <param name="userRoleId">The identifier of the customer role to assign to the user.</param>
    /// <param name="fakeUser">The fake user template containing fallback values.</param>
    /// <param name="rnd">Random instance for generating realistic join/access dates.</param>
    /// <param name="generatedProfile">Optional AI-generated profile with enhanced persona data (name, address, email, favorite team, persona summary).</param>
    /// <returns>A task representing the asynchronous user creation operation.</returns>
    /// <remarks>
    /// Profile data priority:
    /// 1. AI-generated data (if available and valid)
    /// 2. Template data from fake user (fallback)
    ///
    /// Special handling:
    /// - Username: Normalized to remove special characters for better compatibility
    /// - Email: Converted to lowercase
    /// - Dates: DateJoined randomized within 2024-10-01 to 2024-11-27 (59 days), DateLastAccessed between DateJoined and end of range
    /// - Password: All fake users use "P@ssw0rd"
    /// - EmailConfirmed and TermsAccepted set to true for testing purposes
    ///
    /// Persona context:
    /// - Stores full name, city, persona summary, and favorite team in _userContextByUserId
    /// - Used later for generating contextual entry names and team selections
    /// </remarks>
    private async Task CreateNewUserAsync(Guid? userRoleId, FakeUser fakeUser, Random rnd, GeneratedFakeUserProfile? generatedProfile)
    {
        // Generate a random date - DateJoined between 2024-10-01 and 2024-10-01 + 58 days
        var offset = rnd.Next(59); // 0 do 58
        var dateJoined = new DateTime(2024, 10, 1).AddDays(offset);

        // DateLastAccessed - date same as or later than DateJoined
        var accessOffset = rnd.Next(59 - offset + 1); // 0 do (59 - offset)
        var dateLastAccessed = dateJoined.AddDays(accessOffset);

        var firstName = UseOrFallback(generatedProfile?.FirstName, fakeUser.FirstName);
        var lastName = UseOrFallback(generatedProfile?.LastName, fakeUser.LastName);
        var username = NormalizeUsername(generatedProfile?.Username ?? fakeUser.Username, fakeUser.Username);

        var email = UseOrFallback(generatedProfile?.Email, fakeUser.Email).ToLowerInvariant();
        var streetAddress1 = UseOrFallback(generatedProfile?.StreetAddress1, fakeUser.StreetAddress1);
        var streetAddress2 = UseOrFallback(generatedProfile?.StreetAddress2, fakeUser.StreetAddress2);
        var city = UseOrFallback(generatedProfile?.City, fakeUser.City);
        var zip = UseOrFallback(generatedProfile?.ZipPostalCode, fakeUser.ZipPostalCode);

        var personaSummary = TrimToNull(generatedProfile?.PersonaSummary);
        var favoriteTeam = TrimToNull(generatedProfile?.FavoriteTeam);

        var user = new ApplicationUser
        {
            Username = username,
            Email = email,
            PhoneNumber = "123465789",
            FirstName = firstName,
            LastName = lastName,
            StreetAddress1 = streetAddress1,
            StreetAddress2 = streetAddress2,
            City = city,
            ZipPostalCode = zip,
            FakeUser = true,
            EmailConfirmed = true,
            TermsAccepted = true,
            DateCreated = dateJoined,
            DateJoined = dateJoined,
            DateLastAccessed = dateLastAccessed,
            CreatedBy = await GetUserName()
        };

        if (generatedProfile == null)
        {
            Logger.LogWarning("[CreateFakeUser.Users] No AI profile for user {Username} - using FULL template fallback. Template: {TemplateFirstName} {TemplateLastName} ({TemplateEmail})",
                username, fakeUser.FirstName, fakeUser.LastName, fakeUser.Email);
        }
        else
        {
            var usedAiFirstName = !string.IsNullOrWhiteSpace(generatedProfile.FirstName);
            var usedAiLastName = !string.IsNullOrWhiteSpace(generatedProfile.LastName);
            var usedAiUsername = !string.IsNullOrWhiteSpace(generatedProfile.Username);
            var usedAiEmail = !string.IsNullOrWhiteSpace(generatedProfile.Email);
            Logger.LogDebug("[CreateFakeUser.Users] Creating user {Username} ({Email}). AI fields used: FirstName={AiFirst}, LastName={AiLast}, Username={AiUser}, Email={AiEmail}, Persona={HasPersona}, FavTeam={FavTeam}",
                username, email, usedAiFirstName, usedAiLastName, usedAiUsername, usedAiEmail,
                personaSummary != null, favoriteTeam ?? "none");
        }

        await CreateUser(user, "P@ssw0rd", userRoleId);

        if (user.Id is Guid createdUserId)
        {
            var fullName = $"{firstName} {lastName}".Trim();
            _userContextByUserId[createdUserId] = new UserPersonaContext(fullName, username, city, personaSummary, favoriteTeam);
        }
    }


    /// <summary>
    /// Creates a new user in the system using ASP.NET Core Identity and assigns the specified role.
    /// Handles user creation, role assignment, and tracks success/failure counts.
    /// </summary>
    /// <param name="user">The ApplicationUser object with user details (email, name, address, etc.).</param>
    /// <param name="password">The password for the new user account.</param>
    /// <param name="userRoleId">The unique identifier of the role to assign. Must not be null.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="NullReferenceException">
    /// Thrown when userRoleId is null or when the created user's Id is null after successful creation.
    /// </exception>
    /// <exception cref="Exception">
    /// Thrown when user creation or role assignment fails for any reason.
    /// </exception>
    /// <remarks>
    /// Process flow:
    /// 1. Creates user via ApplicationUserManager.CreateAsync
    /// 2. If successful, creates and assigns user role
    /// 3. Adds user ID to _fakeUserList for later group/entry generation
    /// 4. Increments _fakeUsersAdded counter on success
    /// 5. Increments _fakeUsersNotAdded counter on failure
    ///
    /// Error handling:
    /// - Logs all creation errors with detailed descriptions
    /// - Shows error notifications to user via TNS
    /// - Deletes user if role assignment fails (rollback)
    /// - Re-throws exceptions for upstream handling
    /// </remarks>
    private async Task CreateUser(ApplicationUser user, string password, Guid? userRoleId)
    {
        try
        {
            // User creation
            var userResult = await ApplicationUserManager.CreateAsync(user, password);

            if (userResult.Succeeded)
            {
                await vmUserRole.RefreshAsync(() => userRoleDataPortal.CreateAsync());
                // Role creation
                if (userRoleId != null)
                {
                    vmUserRole.Model.RoleId = userRoleId.Value;
                }
                else
                {
                    await ApplicationUserManager.DeleteAsync(user);
                    throw new NullReferenceException("Role ID is null.");
                }

                if (user.Id != null)
                {
                    _fakeUserList.Add(user.Id.Value);
                    vmUserRole.Model.UserId = user.Id.Value;
                }
                else
                {
                    throw new NullReferenceException("User ID is null after creation.");
                }

                await vmUserRole.SaveAsync();

                _fakeUsersAdded++;

                Logger.LogDebug("[CreateFakeUser.Users] User created successfully: {Username} ({Email}), UserId: {UserId}",
                    user.Username, user.Email, user.Id);
            }
            else
            {
                _fakeUsersNotAdded++;
                foreach (var error in userResult.Errors)
                {
                    Logger.LogError("Error on user create: {Error}", error.Description);
                    TNS.ShowError(error.Description);
                }
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "[CreateFakeUser.Users] User not created. Username: {Username}, Email: {Email}",
                user.Username, user.Email);
            TNS.ShowError($"Did not create fake user for {ex.Message}");
            throw;
        }
    }

    #endregion
}
