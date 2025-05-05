
/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_Administrator_Dashboard
                        
AUTHOR	:	Dejan Krivokuca
DATE	:	2025-04-28 11:00:00

INPUTS	: 
OUTPUTS	: 
        @Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure prepares a dashboard for the administrator,
                filtered by field value 
----------------------------------------------------------------------------------------------------
*/

CREATE PROCEDURE [dbo].[usp_Administrator_Dashboard]
    @dlgErrorCode INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Define the start of the current month and year
    DECLARE 
        @StartOfMonth      DATETIME2(7) = DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0),
        @StartOfNextMonth  DATETIME2(7) = DATEADD(MONTH, 1, DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0)),
        @StartOfYear       DATETIME2(7) = DATEADD(YEAR,  DATEDIFF(YEAR,  0, GETDATE()), 0),
        @StartOfNextYear   DATETIME2(7) = DATEADD(YEAR, 1, DATEADD(YEAR, DATEDIFF(YEAR, 0, GETDATE()), 0));

    -- Return all dashboard metrics in one result set
    SELECT
        -- Total number of active users
        ActiveUsers = (SELECT COUNT(DISTINCT u.Id)
                       FROM dbo.TIdentityUser AS u),

        -- Number of users active in the last 5 minutes
        OnlineUsers = (SELECT COUNT(DISTINCT l.UserId)
                       FROM dbo.TIdentityLogin AS l
                       WHERE l.DateCreated >= DATEADD(MINUTE, -5, GETDATE())),

        -- Count of public groups
        PublicGroupCount  = (SELECT SUM(CASE WHEN g.IsPublic = 1 THEN 1 ELSE 0 END)
                             FROM dbo.TGroup AS g),

        -- Count of private groups
        PrivateGroupCount = (SELECT SUM(CASE WHEN g.IsPublic = 0 THEN 1 ELSE 0 END)
                             FROM dbo.TGroup AS g),

        -- Number of groups with at least one payment record
        GroupsPayingFor = (SELECT COUNT(DISTINCT p.TGroupKey)
                           FROM dbo.TPaymentRecord AS p
                           WHERE p.TGroupKey IS NOT NULL),

        -- Placeholder fixed value for total prices
        TotalPrices = 5000.00,

        -- Sum of all payments ever made
        TotalRevenue = (SELECT SUM(p.StripeAmount)
                       FROM dbo.TPaymentRecord AS p),

        -- Revenue for the current month
        MonthlyRevenue = (SELECT SUM(CASE
                                        WHEN p.DateTimePurchased >= @StartOfMonth
                                         AND p.DateTimePurchased <  @StartOfNextMonth
                                        THEN p.StripeAmount
                                        ELSE 0
                                    END)
                          FROM dbo.TPaymentRecord AS p),

        -- Revenue for the current year
        YearlyRevenue = (SELECT SUM(CASE
                                       WHEN p.DateTimePurchased >= @StartOfYear
                                        AND p.DateTimePurchased <  @StartOfNextYear
                                       THEN p.StripeAmount
                                       ELSE 0
                                   END)
                         FROM dbo.TPaymentRecord AS p);

    -- Capture any error code from the last statement
    SET @dlgErrorCode = @@ERROR;
END;