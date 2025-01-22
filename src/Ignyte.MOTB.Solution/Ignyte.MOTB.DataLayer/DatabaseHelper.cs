//
// Class	:	DatabaseHelper.cs
// Author	:  	DLG Software ©  2011 (DLG 5.0.14.3)
// Date		:	1/20/2025 11:24:56 PM
//
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Npgsql;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Concurrent;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Reflection;
using System.Text;
using ConfigurationManager = System.Configuration.ConfigurationManager;


namespace Ignyte.MOTB.DataLayer
{

    #region Enumerations
    
    public enum SupportedDatabases
    {
        SqlServer,
        OleDb,
        Oracle,
        ODBC,
        SQLite,
        Postgres
    }
    
    public enum ConnectionState
    {
        KeepOpen, CloseOnExit
    }
    
    #endregion
    
    public sealed class DatabaseHelper : IDisposable
    {
        [System.Runtime.InteropServices.DllImport("Rpcrt4.dll")]
        private static extern int UuidCreateSequential(ref Guid guid);
    
        #region Class Level Variables
    
        private bool _isDisposed = false;
    
        private ConnectionState _connectionState = ConnectionState.CloseOnExit;
    
        private static bool _shouldLogSQLToCompactFile = false;
        private static bool _shouldLogSQLToDetailFile = false;
        private static bool? _shouldUseBackupServer = null; //If null, value has not been loaded from config OR set by user. This is used to prevent overriding from config
        private static SingletonLogWriter _singletonLogWriter = SingletonLogWriter.Instance;
    
        #endregion
    
        #region Constants
    
        public const string DEFAULT_CONNECTION_STRING_KEY_NAME = "Production";
        private const string PROVIDER_SQL_SERVER_CLIENT = "Microsoft.Data.SqlClient";
        private const string PROVIDER_ORACLE_CLIENT = "Oracle.ManagedDataAccess.Core";
        private const string PROVIDER_OLEDB_CLIENT = "System.Data.OleDb";
        private const string PROVIDER_ODBC_CLIENT = "System.Data.Odbc";
        private const string PROVIDER_SQLITE_CLIENT = "Microsoft.Data.Sqlite.Core";
        private const string PROVIDER_POSTGRES_CLIENT = "Npgsql";
    
        #endregion
    
        #region Constructors / Destructors
    
        /// <summary>
        /// This constructor allows an instance of the database helper to be created and cached
        /// assuming a valid connection string is provided along with the enumeration indicating 
        /// which database provider to utilize.  In the case of a standard application configuration 
        /// file not being utilized, this would be the constructor to use.
        /// </summary>
        ///
        /// <param name="databaseToUse" type="SupportedDatabases">Indicates the type of database to connect with</param>
        /// <param name="connectionString" type = "string">The fully compliant .NET connection string</param>
        ///
        ///	<remarks>
        ///	
        /// <RevisionHistory>        
        /// Author				Date			                Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        public DatabaseHelper(SupportedDatabases databaseToUse, string connectionString )
        {
    	    Initialize(GetFactory(GetFactoryProviderName(databaseToUse)), connectionString);
        }
    
        /// <summary>
        /// This constructor allows an instance of the data access library to be created and cached
        /// assuming a valid connection string is provided along with the enumeration indicating 
        /// which database provider to utilize.  In the case of a standard application configuration 
        /// file not being utilized, this would be the constructor to use.
        /// </summary>
        ///
        /// <param name="databaseToUse" type="SupportedDatabases">Indicates the type of database to connect with</param>
        /// <param name="connectionString" type = "string">The fully compliant .NET connection string</param>
        /// <param name="backupDatabaseToUse" type="SupportedDatabases">Indicates the type of database to connect with</param>
        /// <param name="backupConnectionString" type = "string">The fully compliant .NET connection string</param>
        ///
        ///	<remarks>
        ///	
        /// <RevisionHistory>        
        /// Author				Date			                    Description
        /// DLGenerator			1/20/2025 11:24:56 PM              Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        public DatabaseHelper(SupportedDatabases databaseToUse, string connectionString, SupportedDatabases backupDatabaseToUse, string backupConnectionString )
        {
    	    Initialize(GetFactory(GetFactoryProviderName(databaseToUse)), connectionString, GetFactory(GetFactoryProviderName(backupDatabaseToUse)), backupConnectionString);
        }
    
        /// <summary>
        /// This constructor allows an instance of the data access library to be created and cached and 
        /// it uses the same database provider and connection of an existing DatabaseHelper object.
        /// When passed in DatabaseHelper is null, it determines the type of database to instantiate 
        /// by looking at the configuration section of the config file.
        /// </summary>
        ///
        /// <param name="databaseHelper" type = "DatabaseHelper"></param>Indicates the DatabaseHelper object to use its database provider and connection
        /// 
        ///	<remarks>
        ///	
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        public DatabaseHelper(DatabaseHelper? databaseHelper = null)
        {
            try
            {
                if (databaseHelper is null)
                {
    				var configurationInfo = ConfigurationHelper.GetInfo();
    				Initialize(GetFactory(configurationInfo.ProviderName), configurationInfo.ConnectionString, GetFactory(configurationInfo.BackupProviderName), configurationInfo.BackupConnectionString);
    			}
                else
                {
    				this._connectionState = ConnectionState.KeepOpen;
    				Initialize(databaseHelper);
    			}
                
            }
            catch (Exception ex)
            {
                ProcessException(ex);
            }
        }
    
    
    	/// <summary>
    	/// This constructor allows an instance of the data access library to be created and cached with a connection string and database provider.
    	/// It determines the type of database to instantiate by looking at the configuration section of the config file.
    	/// </summary>
    	///
    	/// <param name="configFileAndPath" type = "string">The path and file name containing the connection string definition to be used.</param>
    	/// <param name="configFileConnectionStringKeyName" type = "string">The key name in the config file that defines the connection string to be used.</param>
    	/// 
    	///	<remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author				Date			                    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM			Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>
    	public DatabaseHelper(string configFileAndPath)
        {
            try
            {
                var configurationInfo = ConfigurationHelper.GetInfo(configFileAndPath);
                Initialize(GetFactory(configurationInfo.ProviderName), configurationInfo.ConnectionString, GetFactory(configurationInfo.BackupProviderName), configurationInfo.BackupConnectionString);
            }
            catch (Exception ex)
            {
                ProcessException(ex);
            }
    
        }
    
        public void Dispose()
        {
            // This object will be cleaned up by the Dispose method.
            // Therefore, you should call GC.SuppressFinalize to
            // take this object off the finalization queue 
            // and prevent finalization code for this object
            // from executing a second time.
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    
        // Executes in two distinct scenarios:
        // If isDisposed equals true, the method has been called directly
        // or indirectly by user's code. Managed and unmanaged resources
        // can be disposed.
        // If disposing equals false, the method has been called by the 
        // runtime from inside the finalizer and you should not reference 
        // other objects. Only unmanaged resources can be disposed.
        private void Dispose(bool isDisposing)
        {
            // Check to see if Dispose has already been called.
            if (!_isDisposed)
            {
                // If isDisposing equals true cleanup all managed and unmanaged resources.
                if (isDisposing)
                {
                    // Dispose managed resources.
                    if (this._connectionState is ConnectionState.CloseOnExit)
                    {
                        CurrentConnection?.Close();
                        CurrentConnection?.Dispose();
                        CurrentConnection = null;
                    }
    
                    CurrentCommand?.Dispose();
                    CurrentCommand = null;
                }
    
                // Call the appropriate methods to clean up 
                // unmanaged resources here.
                // If isDisposing is false, 
                // only the following code is executed.
    
            }
            _isDisposed = true;
        }
    
        #endregion
    
        #region Properties
    
        public int CommandTimeOut { get; set; } = 5000;
        public bool ShouldLogErrors { get; set; } = true;
    	public string ErrorLogFileName { get; set; } = "Generic DataAccess Error Log File.txt";
        public bool ShouldUseBackupServer
        {
            get
            {
                // We need to check to see if a configuration key exists in the 
                // config file as this will override the setting of the property
                // by the programmer.
    
                return _shouldUseBackupServer.HasValue ? _shouldUseBackupServer.Value : false;
            }
            set
            {
                _shouldUseBackupServer = value;
            }
        }
    	public bool ShouldLogSQLToCompactFile
    	{
    		get
    		{
    			// We need to check to see if a configuration key exists in the 
    			// config file as this will override the setting of the property
    			// by the programmer.
    
    			return ConfigurationManager.AppSettings["ShouldLogSQLToCompactFile"] is not null ? ConfigurationManager.AppSettings["ShouldLogSQLToCompactFile"]!.ToUpper().Equals("TRUE") : _shouldLogSQLToCompactFile;
    		}
    		set
    		{
    			_shouldLogSQLToCompactFile = value;
    		}
    	}
    	public string SQLLogCompactFileName
    	{
    		get
    		{
    			return SQLLoggingHelper.SQL_Compact_Log_FileName;
    		}
    		set
    		{
    			SQLLoggingHelper.SQL_Compact_Log_FileName = value;
    		}
    	}
    	public bool ShouldLogSQLToDetailFile
    	{
    		get
    		{
    			// We need to check to see if a configuration key exists in the 
    			// config file as this will override the setting of the property
    			// by the programmer.
    
    			return ConfigurationManager.AppSettings["ShouldLogSQLToDetailFile"] is not null ? ConfigurationManager.AppSettings["ShouldLogSQLToDetailFile"]!.ToUpper().Equals("TRUE") : _shouldLogSQLToDetailFile;
    		}
    		set
    		{
    			_shouldLogSQLToDetailFile = value;
    		}
    	}
    	public string SQLLogDetailFileName
    	{
    		get
    		{
    			return SQLLoggingHelper.SQL_Detail_Log_FileName;
    		}
    		set
    		{
    			SQLLoggingHelper.SQL_Detail_Log_FileName = value;
    		}
    	}
    
        //Primary Server
        public string ConnectionString { get; set; } = string.Empty;
    	public string CurrentServer => GetServerFromConnectionString(ConnectionString);
    
    	public DbProviderFactory? ProviderFactory { get; internal set; }
        public DbConnection? CurrentConnection { get; internal set; }
        public DbTransaction? CurrentTransaction { get; internal set; }
        public DbCommand? CurrentCommand { get; internal set; }
        public DbDataReader? CurrentDataReader { get; internal set; }
    
        public string UserIDFromConnectionString { get; private set; } = string.Empty;
    	public string ServerFromConnectionString { get; private set; } = string.Empty;
    
    	public string LastExecutedSQL { get; private set; } = string.Empty;
    	public TimeSpan LastExecutedSQLTime { get; private set; } = TimeSpan.Zero;
    
        //Backup Server
        public string BackupConnectionString { get; set; } = string.Empty;
    	public string CurrentBackupServer => GetServerFromConnectionString(BackupConnectionString);
    
    	public DbProviderFactory? BackupProviderFactory { get; internal set; }
    	public DbConnection? CurrentBackupConnection { get; internal set; }
        public DbTransaction? CurrentBackupTransaction { get; internal set; }
        public DbCommand? CurrentBackupCommand { get; internal set; }
        public DbDataReader? CurrentBackupDataReader { get; internal set; }
    
    	public string UserIDFromBackupConnectionString { get; private set; } = string.Empty;
    	public string ServerFromBackupConnectionString { get; private set; } = string.Empty;
    
    	public string LastExecutedBackupSQL { get; private set; } = string.Empty;
        public TimeSpan LastExecutedBackupSQLTime { get; private set; } = TimeSpan.Zero;
    
    	#endregion
    
    	#region Methods (Private)
    
    	/// <summary>
    	/// Initializes this DatabaseHelper using another DatabaseHelper.
    	/// </summary>
    	///
    	/// <param name="databaseHelper" type = "DatabaseHelper">The source databaseHelper to use for initialization.</param>
    	///	<remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author				Date			                    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM				Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>
    	private void Initialize(DatabaseHelper databaseHelper)
        {
            try
            {
                //Primary Server Setup
    			ConnectionString = databaseHelper.ConnectionString;
    			ProviderFactory = databaseHelper.ProviderFactory;
                CurrentConnection = databaseHelper.CurrentConnection;
                CurrentTransaction = databaseHelper.CurrentTransaction;
    		
                UserIDFromConnectionString = GetUserIdFromConnectionString(ConnectionString);
                ServerFromConnectionString = GetServerFromConnectionString(ConnectionString);
    
    			CurrentCommand = databaseHelper.ProviderFactory?.CreateCommand();
                if (CurrentCommand is not null)
                {
    				CurrentCommand.Connection = CurrentConnection;
    				CurrentCommand.Transaction = CurrentTransaction;
    			}
                
                //Backup Server Setup
                if (ShouldUseBackupServer)
                {
                    BackupConnectionString = databaseHelper.BackupConnectionString;
                    BackupProviderFactory = databaseHelper.BackupProviderFactory;
                    CurrentBackupConnection = databaseHelper.CurrentBackupConnection;
                    CurrentBackupTransaction = databaseHelper.CurrentBackupTransaction;
    
                    UserIDFromBackupConnectionString = GetUserIdFromConnectionString(BackupConnectionString);
                    ServerFromBackupConnectionString = GetServerFromConnectionString(BackupConnectionString);
    
                    CurrentBackupCommand = databaseHelper.BackupProviderFactory?.CreateCommand();
                    if (CurrentBackupCommand is not null)
                    {
                        CurrentBackupCommand.Connection = CurrentBackupConnection;
                        CurrentBackupCommand.Transaction = CurrentBackupTransaction;
                    }
                }
            }
            catch (Exception ex)
            {
                ProcessException(ex);
            }
        }
    
    	/// <summary>
    	/// Initializes this DatabaseHelper for the provided database.
    	/// </summary>
    	///
    	/// <param name="factory" type = "DbProviderFactory">The database factory to initialize against.</param>
    	/// <param name="connectionString" type = "string">The database connection string.</param>
    	///	<remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author				Date			                    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM				Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>
    	private void Initialize(DbProviderFactory factory, string connectionString, DbProviderFactory? backupFactory = null, string? backupConnectionString = null)
        {
            try
            {
                //Primary Server Setup
                ConnectionString = connectionString;
                ProviderFactory = factory;
    
                UserIDFromConnectionString = GetUserIdFromConnectionString(ConnectionString);
                ServerFromConnectionString = GetServerFromConnectionString(ConnectionString);
    
    			CurrentConnection = factory.CreateConnection();
    			if (CurrentConnection is not null)
                {
                    CurrentConnection.ConnectionString = ConnectionString;
                }
    
    			CurrentCommand = factory.CreateCommand();
                if (CurrentCommand is not null)
                {
                    CurrentCommand.Connection = CurrentConnection;
                    CurrentCommand.Transaction = CurrentTransaction;
    			}
    
                //Backup Server Setup
                if (ShouldUseBackupServer && backupFactory is not null && backupConnectionString is not null)
                {
                    BackupConnectionString = backupConnectionString;
                    BackupProviderFactory = backupFactory;
    
                    UserIDFromBackupConnectionString = GetUserIdFromConnectionString(BackupConnectionString);
                    ServerFromBackupConnectionString = GetServerFromConnectionString(BackupConnectionString);
    
                    CurrentBackupConnection = backupFactory.CreateConnection();
                    if (CurrentBackupConnection is not null)
                    {
                        CurrentBackupConnection.ConnectionString = BackupConnectionString;
                    }
    
                    CurrentBackupCommand = backupFactory.CreateCommand();
                    if (CurrentBackupCommand is not null)
                    {
                        CurrentBackupCommand.Connection = CurrentBackupConnection;
                        CurrentBackupCommand.Transaction = CurrentBackupTransaction;
                    }
                }
            }
            catch (Exception ex)
            {
                ProcessException(ex);
            }
        }
    
        /// <summary>
        /// This method will return a factory instance of a specific database provider based on 
        /// the connection string defined in the ConnectionStrings section of the configuration file.
        /// </summary>
        ///
        /// <param name="connectStringsKeyName" type="string">The name of the connection string to retrieve from the ConnectionStrings section of the configuration file.</param>
        ///
        /// <returns>An instance of the specific factory object requested.</returns>
        /// 
        ///	<remarks>
        ///	
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        private static DbProviderFactory GetFactory(string providerName)
        {
            DbProviderFactory defaultFactory = SqlClientFactory.Instance;
    
            switch (providerName)
            {
                case PROVIDER_SQL_SERVER_CLIENT:
                    return SqlClientFactory.Instance;
    
                case PROVIDER_SQLITE_CLIENT:
                    return SqliteFactory.Instance;
    
                case PROVIDER_POSTGRES_CLIENT:
                    return NpgsqlFactory.Instance;
    
    			case PROVIDER_OLEDB_CLIENT:
    				if (OperatingSystem.IsWindows())
    					return OleDbFactory.Instance;
    				else
    					return defaultFactory;
    
    			case PROVIDER_ODBC_CLIENT:
    				return OdbcFactory.Instance;
    
    			case PROVIDER_ORACLE_CLIENT:
    				return OracleClientFactory.Instance;
            }
    
    		return defaultFactory;
    	}
    
    
        /// <summary>
        /// This method will determine the name of the identified enumerated database.
        /// </summary>
        ///
        /// <param name="databaseToUse" type="SupportedDatabases">The enumeration of the database in which to find it's name.</param>
        ///
        /// <returns>The name of the database factory provider.</returns>
        /// 
        ///	<remarks>
        ///	
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        private string GetFactoryProviderName(SupportedDatabases databaseToUse)
        {
            var newFactoryName = string.Empty;
            switch (databaseToUse)
            {
                case SupportedDatabases.SqlServer:
                    newFactoryName = PROVIDER_SQL_SERVER_CLIENT;
                    break;
    
                case SupportedDatabases.OleDb:
                    newFactoryName = PROVIDER_OLEDB_CLIENT;
                    break;
    
                case SupportedDatabases.Oracle:
                    newFactoryName = PROVIDER_ORACLE_CLIENT;
                    break;
    
                case SupportedDatabases.ODBC:
                    newFactoryName = PROVIDER_ODBC_CLIENT;
                    break;
    
                case SupportedDatabases.SQLite:
                    newFactoryName = PROVIDER_SQLITE_CLIENT;
                    break;
    
                case SupportedDatabases.Postgres:
                    newFactoryName = PROVIDER_POSTGRES_CLIENT;
                    break;
    		}
            return newFactoryName;
        }
    
        /// <summary>
        /// This method writes the given text to a text file.
        /// </summary>
        ///
        /// <param name="text" type="string">The information to write to the file.</param>
        /// 
        ///	<remarks>
        ///	
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        private void WriteToLog(string text)
        {
            _singletonLogWriter.WriteText(DateTime.Now.ToString("yyyy/MM/dd hh:mm") + " - " + text, ErrorLogFileName);
        }
    
        private void LogSQLStatementsIfNecessary(DbCommand commandToLog)
        {
            // determine if the application has been configured to record
            // sql statements to a file.
    
            if (ShouldLogSQLToCompactFile && ShouldLogSQLToDetailFile)
            {
                SQLLoggingHelper.LogSQLStatement(commandToLog, SQLLoggingHelper.LoggingStyle.Both);
            }
            else if (ShouldLogSQLToCompactFile)
            {
                SQLLoggingHelper.LogSQLStatement(commandToLog, SQLLoggingHelper.LoggingStyle.Compact);
            }
            else if (ShouldLogSQLToDetailFile)
            {
                SQLLoggingHelper.LogSQLStatement(commandToLog, SQLLoggingHelper.LoggingStyle.Detailed);
            }
        }
    
    	#endregion
    
    	// ---------------------------
    	// Transaction Related Methods
    	// ---------------------------
    
    	#region Transaction Related Methods
    
    	/// <summary>
    	/// Marks the beginning of a transaction with a default Isolation Level of ReadUncommited.
    	/// </summary>
    	///
    	///	<remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author				Date			                    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM				Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>
    	public void BeginTransaction()
        {
            BeginTransaction(IsolationLevel.ReadCommitted);
        }
    
        /// <summary>
        /// Marks the beginning of a transaction.
        /// </summary>
        ///
        /// <param name="isolationLevel" type="IsolationLevel">The locking level in which to run this transaction.</param>
        /// 
        ///	<remarks>
        ///	
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        public void BeginTransaction(IsolationLevel isolationLevel)
        {
            try
            {
    			if (CurrentConnection is null)
    				throw new NullReferenceException(nameof(CurrentConnection));
    
                if (CurrentCommand is null)
                    throw new NullReferenceException(nameof(CurrentCommand));
                
                //Primary Server
    			if (CurrentConnection.State is System.Data.ConnectionState.Closed)
    				CurrentConnection.Open();
    
    			CurrentTransaction = CurrentConnection.BeginTransaction(isolationLevel);
    			CurrentCommand.Transaction = CurrentTransaction;
    
                //Backup Server
                try
                {
    				if (ShouldUseBackupServer && CurrentBackupConnection is not null && CurrentBackupCommand is not null)
    				{
    					if (CurrentBackupConnection.State is System.Data.ConnectionState.Closed)
    						CurrentBackupConnection.Open();
    
    					CurrentBackupTransaction = CurrentBackupConnection.BeginTransaction(isolationLevel);
    					CurrentBackupCommand.Transaction = CurrentBackupTransaction;
    				}
    			}
                catch (Exception ex)
                {
                    ProcessException(ex, false);
                }
                
    		}
            catch (Exception ex)
            {
                ProcessException(ex);
            }
        }
    
        public async Task BeginTransactionAsync(IsolationLevel isolationLevel)
        {
    		try
    		{
    			if (CurrentConnection is null)
    				throw new NullReferenceException(nameof(CurrentConnection));
    
    			if (CurrentCommand is null)
    				throw new NullReferenceException(nameof(CurrentCommand));
    
    			//Primary Server
    			if (CurrentConnection.State is System.Data.ConnectionState.Closed)
    				await CurrentConnection.OpenAsync();
    
    			CurrentTransaction = await CurrentConnection.BeginTransactionAsync(isolationLevel);
    			CurrentCommand.Transaction = CurrentTransaction;
    
                //Backup Server
                try
                {
    				if (ShouldUseBackupServer && CurrentBackupConnection is not null && CurrentBackupCommand is not null)
    				{
    					if (CurrentBackupConnection.State is System.Data.ConnectionState.Closed)
    						await CurrentBackupConnection.OpenAsync();
    
    					CurrentBackupTransaction = await CurrentBackupConnection.BeginTransactionAsync(isolationLevel);
    					CurrentBackupCommand.Transaction = CurrentBackupTransaction;
    				}
    			}
                catch (Exception ex)
                {
                    ProcessException(ex, false);
                }
    		}
    		catch (Exception ex)
    		{
    			ProcessException(ex);
    		}
    	}
    
        /// <summary>
        /// Commits a transaction.
        /// </summary>
        /// 
        ///	<remarks>
        ///	
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        public void CommitTransaction()
        {
            try
            {
    			if (CurrentTransaction is not null)
    			{
                    //Primary Server
    				CurrentTransaction.Commit();
    
                    //Backup Server
                    try
                    {
    					if (CurrentBackupTransaction is not null)
    					{
                            CurrentBackupTransaction.Commit();
    					}
    
    					CurrentBackupTransaction?.Dispose();
    					CurrentBackupTransaction = null;
    				}
                    catch (Exception ex)
                    {
                        ProcessException(ex, false);
                    }
    			}
    
    			CurrentTransaction?.Dispose();
    			CurrentTransaction = null;
    		}
            catch (Exception ex)
            {
                ProcessException(ex);
            }
        }
    
    	/// <summary>
    	/// Commits a transaction.
    	/// </summary>
    	/// 
    	///	<remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author				Date			                    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM				Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>
    	public async Task CommitTransactionAsync()
        {
    		try
    		{
    			if (CurrentTransaction is not null)
    			{
    				//Primary Server
    				await CurrentTransaction.CommitAsync();
    
    				//Backup Server
    				try
    				{
    					if (CurrentBackupTransaction is not null)
    					{
    						await CurrentBackupTransaction.CommitAsync();
    					}
    
    					CurrentBackupTransaction?.Dispose();
    					CurrentBackupTransaction = null;
    				}
    				catch (Exception ex)
    				{
    					ProcessException(ex, false);
    				}
    			}
    
    			CurrentTransaction?.Dispose();
    			CurrentTransaction = null;
    		}
    		catch (Exception ex)
    		{
    			ProcessException(ex);
    		}
    	}
    
        /// <summary>
        /// Rollbacks a transaction.
        /// </summary>
        /// 
        ///	<remarks>
        ///	
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        public void RollbackTransaction()
        {
            try
            {
                if (CurrentTransaction is not null)
                {
                    //Primary Server
                    CurrentTransaction.Rollback();
    
                    //Backup Server
                    try
                    {
    					if (CurrentBackupTransaction is not null)
    					{
    						CurrentBackupTransaction.Rollback();
    					}
    
    					CurrentBackupTransaction?.Dispose();
    					CurrentBackupTransaction = null;
    				}
                    catch (Exception ex)
                    {
                        ProcessException(ex, false);
                    }
                }
    
    			CurrentTransaction?.Dispose();
    			CurrentTransaction = null;
    		}
            catch (Exception ex)
            {
                ProcessException(ex);
            }
        }
    
    	/// <summary>
    	/// Rollbacks a transaction.
    	/// </summary>
    	/// 
    	///	<remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author				Date			                    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM				Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>
    	public async Task RollbackTransactionAsync()
        {
    		try
    		{
    			if (CurrentTransaction is not null)
    			{
    				//Primary Server
    				await CurrentTransaction.RollbackAsync();
    
    				//Backup Server
    				try
    				{
    					if (CurrentBackupTransaction is not null)
    					{
    						await CurrentBackupTransaction.RollbackAsync();
    					}
    
    					CurrentBackupTransaction?.Dispose();
    					CurrentBackupTransaction = null;
    				}
    				catch (Exception ex)
    				{
    					ProcessException(ex, false);
    				}
    			}
    
                CurrentTransaction?.Dispose();
                CurrentTransaction = null;
    		}
    		catch (Exception ex)
    		{
    			ProcessException(ex);
    		}
    	}
    
        #endregion
    
        // -------------------------
        // Parameter Related Methods
        // -------------------------
    
        #region Parameter Related Methods
        /// <summary>
        /// Creates a new parameter on the current factory.
        /// </summary>
        ///	
        /// <returns>A DbParameter object representing a parameter to pass to a stored procedure.</returns>
        /// 
        /// <remarks>
        ///	
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        public DbParameter? CreateParameter()
        {
            return ProviderFactory?.CreateParameter();
        }
    
        /// <summary>
        /// Adds a parameter to the call list prior to executing a stored procedure.
        /// </summary>
        ///
        /// <param name="parameter" type="DbParameter">The parameter to pass to the stored procedure.</param>
        ///	
        /// <returns>An integer representing the index of the added parameter.</returns>
        /// 
        /// <remarks>
        ///	
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        public int AddParameter(DbParameter parameter)
        {
            if (CurrentCommand is null)
                return -1;
    
            var index = CurrentCommand.Parameters.Add(parameter);
    
            if (ShouldUseBackupServer && CurrentBackupCommand is not null)
            {
                CurrentBackupCommand.Parameters.Add(parameter);
            }
    
    		return index;
        }
    
    	/// <summary>
    	/// Adds a parameter to the call list prior to executing a stored procedure.
    	/// </summary>
    	///
    	/// <param name="name" type="string">The name of the parameter as defined in the stored procedure.</param>
    	/// <param name="value" type="object">The value of the parameter to pass to the stored procedure.</param> 
    	/// 
    	///	
    	/// <returns>An integer representing the index of the added parameter.</returns>
    	/// 
    	/// <remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author				Date			                    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM				Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>
    	public int AddParameter(string name, object value)
        {
            var p = ProviderFactory?.CreateParameter();
    
            if (p is null || CurrentCommand is null)
                return -1;
    
            p.ParameterName = name;
            p.Value = value;
    
            var index = CurrentCommand.Parameters.Add(p);
    
            if (ShouldUseBackupServer && CurrentBackupCommand is not null)
    		{
    			CurrentBackupCommand.Parameters.Add(p);
    		}
    
            return index;
        }
    
    	/// <summary>
    	/// Adds a parameter to the current command parameters collection.
    	/// </summary>
    	///	
    	/// <param name="name" type="">The name of the parameter to add to the collection.</param>
    	/// <param name="value" type="">The value of the parameter.</param>
    	/// <param name="dataType" type="">The data type the parameter.</param>
    	/// 
    	/// <returns>An integer representing the index of the added parameter.</returns>
    	/// 
    	/// <remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author					        Date		    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM				Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>
    	public int AddParameter(string name, object value, DbType dataType)
    	{
    		var p = ProviderFactory?.CreateParameter();
    
    		if (p is null || CurrentCommand is null)
    			return -1;
    
    		p.ParameterName = name;
    		p.Value = value;
    		p.DbType = dataType;
    
    		var index = CurrentCommand.Parameters.Add(p);
    
    		if (ShouldUseBackupServer && CurrentBackupCommand is not null)
    		{
    			CurrentBackupCommand.Parameters.Add(p);
    		}
    
    		return index;
    	}
    
    	/// <summary>
    	/// Adds a parameter to the current command parameters collection.
    	/// </summary>
    	///	
    	/// <param name="name" type="">The name of the parameter to add to the collection.</param>
    	/// <param name="value" type="">The value of the parameter.</param>
    	/// <param name="direction" type="">The direction the variable.</param>
    	/// 
    	/// <returns>An integer representing the index of the added parameter.</returns>
    	/// 
    	/// <remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author				Date			                    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM				Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>
    	public int AddParameter(string name, object value, ParameterDirection direction)
    	{
    		var p = ProviderFactory?.CreateParameter();
    
    		if (p is null || CurrentCommand is null)
    			return -1;
    
    		p.ParameterName = name;
    		p.Value = value;
    		p.Direction = direction;
    
    		var index = CurrentCommand.Parameters.Add(p);
    
    		if (ShouldUseBackupServer && CurrentBackupCommand is not null)
    		{
    			CurrentBackupCommand.Parameters.Add(p);
    		}
    
    		return index;
    	}
    
    	/// <summary>
    	/// Adds a parameter to the current command parameters collection.
    	/// </summary>
    	///	
    	/// <param name="name" type="">The name of the parameter to add to the collection.</param>
    	/// <param name="value" type="">The value of the parameter.</param>
    	/// <param name="dataType" type="">The data type the parameter.</param>
    	/// <param name="direction" type="">The direction the variable.</param>
    	/// 
    	/// <returns>An integer representing the index of the added parameter.</returns>
    	/// 
    	/// <remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author					        Date		    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM				Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>
    	public int AddParameter(string name, object value, DbType dataType, ParameterDirection direction)
        {
    		var p = ProviderFactory?.CreateParameter();
    
    		if (p is null || CurrentCommand is null)
    			return -1;
    
    		p.ParameterName = name;
            p.Value = value;
            p.Direction = direction;
            p.DbType = dataType;
    
    		var index = CurrentCommand.Parameters.Add(p);
    
    		if (ShouldUseBackupServer && CurrentBackupCommand is not null)
    		{
    			CurrentBackupCommand.Parameters.Add(p);
    		}
    
    		return index;
    	}
    
    	/// <summary>
    	/// Adds a parameter to the command parameters collection. Note: This will not add it to the backup server command.
    	/// </summary>
    	/// <param name="command">The command to add the parameter to.</param>
    	/// <param name="name" type="">The name of the parameter to add to the collection.</param>
    	/// <param name="value" type="">The value of the parameter.</param>
    	/// <param name="direction" type="">The direction the variable.</param>
    	/// <returns>An integer representing the index of the added parameter.</returns>
    	public int AddParameterToCommand(DbCommand command, string name, object value, ParameterDirection direction)
        {
    		var p = ProviderFactory?.CreateParameter();
    
    		if (p is null)
    			return -1;
    
    		p.ParameterName = name;
            p.Value = value;
            p.Direction = direction;
    
    		return command.Parameters.Add(p);
    	}
    
    	#endregion
    
    	// ------------------------
    	// NonQuery Related Methods
    	// ------------------------
    
    	#region NonQuery Related Methods
    
    	public ExecutionResult<int> ExecuteNonQuery(string spName)
        {
            return ExecuteNonQuery(spName, CommandType.StoredProcedure, ConnectionState.CloseOnExit);
        }
    
        public ExecutionResult<int> ExecuteNonQuery(string sqlStatement, CommandType commandType)
        {
            return ExecuteNonQuery(sqlStatement, commandType, ConnectionState.CloseOnExit);
        }
    
        public ExecutionResult<int> ExecuteNonQuery(string sqlStatement, CommandType commandType, ConnectionState connectionState)
        {
            if (CurrentCommand is null)
                throw new NullReferenceException(nameof(CurrentCommand));
    
    		if (CurrentConnection is null)
    			throw new NullReferenceException(nameof(CurrentConnection));
    
            var executionResult = new ExecutionResult<int>(0);
    
    		CurrentCommand.CommandText = sqlStatement;
            CurrentCommand.CommandType = commandType;
            CurrentCommand.CommandTimeout = CommandTimeOut;
    
            try
            {
                if (!TransactionHelper.IsInTransactionMode && CurrentConnection.State is System.Data.ConnectionState.Closed)
                {
                    CurrentConnection.Open();
                }
    
                var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
                if (TransactionHelper.IsInTransactionMode)
                    executionResult.Result = TransactionHelper.ExecuteNonQuery((DatabaseHelper)this.MemberwiseClone());
                else
    				executionResult.Result = CurrentCommand.ExecuteNonQuery();
    

                LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime); // return the amount of time it took to execute
                LastExecutedSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentCommand);
    
    			executionResult.WasSuccessful = true;
            }
            catch (Exception ex)
            {
    			executionResult.WasSuccessful = false;
                ProcessException(ex);
            }
            finally
            {
                // Revision: MWO - 4-18-2013
                // Added sql statement logging 
                LogSQLStatementsIfNecessary(CurrentCommand);
    
                CurrentCommand.Parameters.Clear();
                if (connectionState is ConnectionState.CloseOnExit && CurrentCommand.Transaction is null)
                {
                    CurrentConnection.Close();
                }
            }
            return executionResult;
        }
    
    	public async Task<ExecutionResult<int>> ExecuteNonQueryAsync(string spName)
    	{
    		return await ExecuteNonQueryAsync(spName, CommandType.StoredProcedure, ConnectionState.CloseOnExit);
    	}
    
    	public async Task<ExecutionResult<int>> ExecuteNonQueryAsync(string sqlStatement, CommandType commandType)
    	{
    		return await ExecuteNonQueryAsync(sqlStatement, commandType, ConnectionState.CloseOnExit);
    	}
    
    
    	public async Task<ExecutionResult<int>> ExecuteNonQueryAsync(string sqlStatement, CommandType commandType, ConnectionState connectionState)
        {
    		if (CurrentCommand is null)
    			throw new NullReferenceException(nameof(CurrentCommand));
    
    		if (CurrentConnection is null)
    			throw new NullReferenceException(nameof(CurrentConnection));
    
    		var executionResult = new ExecutionResult<int>(0);
    
    		CurrentCommand.CommandText = sqlStatement;
    		CurrentCommand.CommandType = commandType;
    		CurrentCommand.CommandTimeout = CommandTimeOut;
    
    		try
    		{
    			if (!TransactionHelper.IsInTransactionMode && CurrentConnection.State is System.Data.ConnectionState.Closed)
    			{
    				await CurrentConnection.OpenAsync();
    			}
    
    			var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
    			if (TransactionHelper.IsInTransactionMode)
    				executionResult.Result = await TransactionHelper.ExecuteNonQueryAsync((DatabaseHelper)this.MemberwiseClone());
    			else
    				executionResult.Result = await CurrentCommand.ExecuteNonQueryAsync();
    
    			
				LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime); // return the amount of time it took to execute
    			LastExecutedSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentCommand);
    
    			executionResult.WasSuccessful = true;
    		}
    		catch (Exception ex)
    		{
    			executionResult.WasSuccessful = false;
    			ProcessException(ex);
    		}
    		finally
    		{
    			// Revision: MWO - 4-18-2013
    			// Added sql statement logging 
    			LogSQLStatementsIfNecessary(CurrentCommand);
    
    			CurrentCommand.Parameters.Clear();
    
    			if (connectionState is ConnectionState.CloseOnExit && CurrentCommand.Transaction is null)
    			{
    				await CurrentConnection.CloseAsync();
    			}
    		}
    		return executionResult;
    	}
        
        #endregion
    
        #region NonQuery Related Methods (Backup Server)
    
        public ExecutionResult<int> ExecuteNonQueryOnBackupServer(string spName)
    	{
    		return ExecuteNonQueryOnBackupServer(spName, CommandType.StoredProcedure, ConnectionState.CloseOnExit);
    	}
    
    	public ExecutionResult<int> ExecuteNonQueryOnBackupServer(string sqlStatement, CommandType commandType)
    	{
    		return ExecuteNonQueryOnBackupServer(sqlStatement, commandType, ConnectionState.CloseOnExit);
    	}
    
    	public ExecutionResult<int> ExecuteNonQueryOnBackupServer(string sqlStatement, CommandType commandType, ConnectionState connectionState)
    	{
    		if (CurrentBackupCommand is null)
    			throw new NullReferenceException(nameof(CurrentBackupCommand));
    
    		if (CurrentBackupConnection is null)
    			throw new NullReferenceException(nameof(CurrentBackupConnection));
    
    		var executionResult = new ExecutionResult<int>(0);
    
    		CurrentBackupCommand.CommandText = sqlStatement;
    		CurrentBackupCommand.CommandType = commandType;
    		CurrentBackupCommand.CommandTimeout = CommandTimeOut;
    
    		try
    		{
    			if (!TransactionHelper.IsInTransactionMode && CurrentBackupConnection.State is System.Data.ConnectionState.Closed)
    			{
    				CurrentBackupConnection.Open();
    			}
    
    			var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
    			if (TransactionHelper.IsInTransactionMode)
    				executionResult.Result = TransactionHelper.ExecuteNonQueryOnBackupServer((DatabaseHelper)this.MemberwiseClone());
    			else
    				executionResult.Result = CurrentBackupCommand.ExecuteNonQuery();
    
    			
				LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime); // return the amount of time it took to execute
    			LastExecutedBackupSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentBackupCommand);
    
    			executionResult.WasSuccessful = true;
    		}
    		catch (Exception ex)
    		{
    			executionResult.WasSuccessful = false;
    			ProcessException(ex);
    		}
    		finally
    		{
    			// Revision: MWO - 4-18-2013
    			// Added sql statement logging 
    			LogSQLStatementsIfNecessary(CurrentBackupCommand);
    
    			CurrentBackupCommand.Parameters.Clear();
    			if (connectionState is ConnectionState.CloseOnExit && CurrentBackupCommand.Transaction is null)
    			{
    				CurrentBackupConnection.Close();
    			}
    		}
    		return executionResult;
    	}
    
    	public async Task<ExecutionResult<int>> ExecuteNonQueryOnBackupServerAsync(string spName)
    	{
    		return await ExecuteNonQueryOnBackupServerAsync(spName, CommandType.StoredProcedure, ConnectionState.CloseOnExit);
    	}
    
    	public async Task<ExecutionResult<int>> ExecuteNonQueryOnBackupServerAsync(string sqlStatement, CommandType commandType)
    	{
    		return await ExecuteNonQueryOnBackupServerAsync(sqlStatement, commandType, ConnectionState.CloseOnExit);
    	}
    
    	public async Task<ExecutionResult<int>> ExecuteNonQueryOnBackupServerAsync(string sqlStatement, CommandType commandType, ConnectionState connectionState)
    	{
    		if (CurrentBackupCommand is null)
    			throw new NullReferenceException(nameof(CurrentBackupCommand));
    
    		if (CurrentBackupConnection is null)
    			throw new NullReferenceException(nameof(CurrentBackupConnection));
    
    		var executionResult = new ExecutionResult<int>(0);
    
    		CurrentBackupCommand.CommandText = sqlStatement;
    		CurrentBackupCommand.CommandType = commandType;
    		CurrentBackupCommand.CommandTimeout = CommandTimeOut;
    
    		try
    		{
    			if (!TransactionHelper.IsInTransactionMode && CurrentBackupConnection.State is System.Data.ConnectionState.Closed)
    			{
    				await CurrentBackupConnection.OpenAsync();
    			}
    
    			var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
    			if (TransactionHelper.IsInTransactionMode)
    				executionResult.Result = await TransactionHelper.ExecuteNonQueryOnBackupServerAsync((DatabaseHelper)this.MemberwiseClone());
    			else
    				executionResult.Result = await CurrentBackupCommand.ExecuteNonQueryAsync();
    
    			
				LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime); // return the amount of time it took to execute
    			LastExecutedBackupSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentBackupCommand);
    
    			executionResult.WasSuccessful = true;
    		}
    		catch (Exception ex)
    		{
    			executionResult.WasSuccessful = false;
    			ProcessException(ex);
    		}
    		finally
    		{
    			// Revision: MWO - 4-18-2013
    			// Added sql statement logging 
    			LogSQLStatementsIfNecessary(CurrentBackupCommand);
    
    			CurrentBackupCommand.Parameters.Clear();
    			if (connectionState is ConnectionState.CloseOnExit && CurrentBackupCommand.Transaction is null)
    			{
    				await CurrentBackupConnection.CloseAsync();
    			}
    		}
    		return executionResult;
    	}
    
    	#endregion
    
    	// ----------------------
    	// Scalar Related Methods
    	// ----------------------
    
    	#region Scalar Related Methods
    
    	public ExecutionResult<object> ExecuteScalar(string spName)
        {
            return ExecuteScalar(spName, CommandType.StoredProcedure, ConnectionState.CloseOnExit);
        }
    
        public ExecutionResult<object> ExecuteScalar(string sqlStatement, CommandType commandType)
        {
            return ExecuteScalar(sqlStatement, commandType, ConnectionState.CloseOnExit);
        }
    
        public ExecutionResult<object> ExecuteScalar(string sqlStatement, CommandType commandType, ConnectionState connectionState)
        {
    		if (CurrentCommand is null)
    			throw new NullReferenceException(nameof(CurrentCommand));
    
    		if (CurrentConnection is null)
    			throw new NullReferenceException(nameof(CurrentConnection));
    
    		var executionResult = new ExecutionResult<object>();
    
    		CurrentCommand.CommandText = sqlStatement;
            CurrentCommand.CommandType = commandType;
            CurrentCommand.CommandTimeout = CommandTimeOut;
            
            try
            {
                if (!TransactionHelper.IsInTransactionMode && CurrentConnection.State is System.Data.ConnectionState.Closed)
                {
                    CurrentConnection.Open();
                }
    
                var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
                if (TransactionHelper.IsInTransactionMode)
                    executionResult.Result = TransactionHelper.ExecuteScalar((DatabaseHelper)this.MemberwiseClone());
                else
    				executionResult.Result = CurrentCommand.ExecuteScalar();
    
    			
				LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime); // return the amount of time it took to execute
    			LastExecutedSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentCommand);
    
    			executionResult.WasSuccessful = true;
            }
            catch (Exception ex)
            {
    			executionResult.WasSuccessful = false;
                ProcessException(ex);
            }
            finally
            {
                // Revision: MWO - 4-18-2013
                // Added sql statement logging 
                LogSQLStatementsIfNecessary(CurrentCommand);
    
                CurrentCommand.Parameters.Clear();
    
                if (connectionState is ConnectionState.CloseOnExit && CurrentCommand.Transaction is null)
                {
                    CurrentConnection.Close();
                }
            }
    
            return executionResult;
        }
    
    	public async Task<ExecutionResult<object>> ExecuteScalarAsync(string spName)
    	{
    		return await ExecuteScalarAsync(spName, CommandType.StoredProcedure, ConnectionState.CloseOnExit);
    	}
    
    	public async Task<ExecutionResult<object>> ExecuteScalarAsync(string sqlStatement, CommandType commandType)
    	{
    		return await ExecuteScalarAsync(sqlStatement, commandType, ConnectionState.CloseOnExit);
    	}
    
    	public async Task<ExecutionResult<object>> ExecuteScalarAsync(string sqlStatement, CommandType commandType, ConnectionState connectionState)
        {
    		if (CurrentCommand is null)
    			throw new NullReferenceException(nameof(CurrentCommand));
    
    		if (CurrentConnection is null)
    			throw new NullReferenceException(nameof(CurrentConnection));
    
    		var executionResult = new ExecutionResult<object>();
    
    		CurrentCommand.CommandText = sqlStatement;
    		CurrentCommand.CommandType = commandType;
    		CurrentCommand.CommandTimeout = CommandTimeOut;
    
    		try
    		{
    			if (!TransactionHelper.IsInTransactionMode && CurrentConnection.State is System.Data.ConnectionState.Closed)
    			{
    				await CurrentConnection.OpenAsync();
    			}
    
    			var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
    			if (TransactionHelper.IsInTransactionMode)
    				executionResult.Result = await TransactionHelper.ExecuteScalarAsync((DatabaseHelper)this.MemberwiseClone());
    			else
    				executionResult.Result = await CurrentCommand.ExecuteScalarAsync();
    
    			
				LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime); // return the amount of time it took to execute
    			LastExecutedSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentCommand);
    
    			executionResult.WasSuccessful = true;
    		}
    		catch (Exception ex)
    		{
    			executionResult.WasSuccessful = false;
    			ProcessException(ex);
    		}
    		finally
    		{
    			// Revision: MWO - 4-18-2013
    			// Added sql statement logging 
    			LogSQLStatementsIfNecessary(CurrentCommand);
    
    			CurrentCommand.Parameters.Clear();
    
    			if (connectionState is ConnectionState.CloseOnExit && CurrentCommand.Transaction is null)
    			{
    				await CurrentConnection.CloseAsync();
    			}
    		}
    
    		return executionResult;
    	}
    
    	#endregion
    
    	#region Scalar Related Methods (Backup Server)
    
    	public ExecutionResult<object> ExecuteScalarOnBackupServer(string spName)
    	{
    		return ExecuteScalarOnBackupServer(spName, CommandType.StoredProcedure, ConnectionState.CloseOnExit);
    	}
    
    	public ExecutionResult<object> ExecuteScalarOnBackupServer(string sqlStatement, CommandType commandType)
    	{
    		return ExecuteScalarOnBackupServer(sqlStatement, commandType, ConnectionState.CloseOnExit);
    	}
    
    	public ExecutionResult<object> ExecuteScalarOnBackupServer(string sqlStatement, CommandType commandType, ConnectionState connectionState)
    	{
    		if (CurrentBackupCommand is null)
    			throw new NullReferenceException(nameof(CurrentBackupCommand));
    
    		if (CurrentBackupConnection is null)
    			throw new NullReferenceException(nameof(CurrentBackupConnection));
    
    		var executionResult = new ExecutionResult<object>();
    
    		CurrentBackupCommand.CommandText = sqlStatement;
    		CurrentBackupCommand.CommandType = commandType;
    		CurrentBackupCommand.CommandTimeout = CommandTimeOut;
    
    		try
    		{
    			if (!TransactionHelper.IsInTransactionMode && CurrentBackupConnection.State is System.Data.ConnectionState.Closed)
    			{
    				CurrentBackupConnection.Open();
    			}
    
    			var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
    			if (TransactionHelper.IsInTransactionMode)
    				executionResult.Result = TransactionHelper.ExecuteScalarOnBackupServer((DatabaseHelper)this.MemberwiseClone());
    			else
    				executionResult.Result = CurrentBackupCommand.ExecuteScalar();
    
    			
				LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime); // return the amount of time it took to execute
    			LastExecutedBackupSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentBackupCommand);
    
    			executionResult.WasSuccessful = true;
    		}
    		catch (Exception ex)
    		{
    			executionResult.WasSuccessful = false;
    			ProcessException(ex);
    		}
    		finally
    		{
    			// Revision: MWO - 4-18-2013
    			// Added sql statement logging 
    			LogSQLStatementsIfNecessary(CurrentBackupCommand);
    
    			CurrentBackupCommand.Parameters.Clear();
    
    			if (connectionState is ConnectionState.CloseOnExit && CurrentBackupCommand.Transaction is null)
    			{
    				CurrentBackupConnection.Close();
    			}
    		}
    
    		return executionResult;
    	}
    
    	public async Task<ExecutionResult<object>> ExecuteScalarOnBackupServerAsync(string spName)
    	{
    		return await ExecuteScalarOnBackupServerAsync(spName, CommandType.StoredProcedure, ConnectionState.CloseOnExit);
    	}
    
    	public async Task<ExecutionResult<object>> ExecuteScalarOnBackupServerAsync(string sqlStatement, CommandType commandType)
    	{
    		return await ExecuteScalarOnBackupServerAsync(sqlStatement, commandType, ConnectionState.CloseOnExit);
    	}
    
    	public async Task<ExecutionResult<object>> ExecuteScalarOnBackupServerAsync(string sqlStatement, CommandType commandType, ConnectionState connectionState)
    	{
    		if (CurrentBackupCommand is null)
    			throw new NullReferenceException(nameof(CurrentBackupCommand));
    
    		if (CurrentBackupConnection is null)
    			throw new NullReferenceException(nameof(CurrentBackupConnection));
    
    		var executionResult = new ExecutionResult<object>();
    
    		CurrentBackupCommand.CommandText = sqlStatement;
    		CurrentBackupCommand.CommandType = commandType;
    		CurrentBackupCommand.CommandTimeout = CommandTimeOut;
    
    		try
    		{
    			if (!TransactionHelper.IsInTransactionMode && CurrentBackupConnection.State is System.Data.ConnectionState.Closed)
    			{
    				await CurrentBackupConnection.OpenAsync();
    			}
    
    			var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
    			if (TransactionHelper.IsInTransactionMode)
    				executionResult.Result = await TransactionHelper.ExecuteScalarOnBackupServerAsync((DatabaseHelper)this.MemberwiseClone());
    			else
    				executionResult.Result = await CurrentBackupCommand.ExecuteScalarAsync();
    
    			
				LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime); // return the amount of time it took to execute
    			LastExecutedBackupSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentBackupCommand);
    
    			executionResult.WasSuccessful = true;
    		}
    		catch (Exception ex)
    		{
    			executionResult.WasSuccessful = false;
    			ProcessException(ex);
    		}
    		finally
    		{
    			// Revision: MWO - 4-18-2013
    			// Added sql statement logging 
    			LogSQLStatementsIfNecessary(CurrentBackupCommand);
    
    			CurrentBackupCommand.Parameters.Clear();
    
    			if (connectionState is ConnectionState.CloseOnExit && CurrentBackupCommand.Transaction is null)
    			{
    				await CurrentBackupConnection.CloseAsync();
    			}
    		}
    
    		return executionResult;
    	}
    
    	#endregion
    
    	// -----------------------------
    	// ExecuteReader Related Methods
    	// -----------------------------
    
    	#region ExecuteReader Related Methods
    
    	public ExecutionResult<DbDataReader> ExecuteReader(string spName)
        {
            return ExecuteReader(spName, CommandType.StoredProcedure, ConnectionState.CloseOnExit);
        }
    
        public ExecutionResult<DbDataReader> ExecuteReader(string sqlStatement, CommandType commandType)
        {
            return ExecuteReader(sqlStatement, commandType, ConnectionState.CloseOnExit);
        }
    
        public ExecutionResult<DbDataReader> ExecuteReader(string sqlStatement, CommandType commandType, ConnectionState connectionState)
        {
    		if (CurrentCommand is null)
    			throw new NullReferenceException(nameof(CurrentCommand));
    
    		if (CurrentConnection is null)
    			throw new NullReferenceException(nameof(CurrentConnection));
    
    		var executionResult = new ExecutionResult<DbDataReader>();
    
    		CurrentCommand.CommandText = sqlStatement;
            CurrentCommand.CommandType = commandType;
            CurrentCommand.CommandTimeout = CommandTimeOut;
    
            try
            {
                if (!TransactionHelper.IsInTransactionMode && CurrentConnection.State is System.Data.ConnectionState.Closed)
                {
                    CurrentConnection.Open();
                }
    
                var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
                if (connectionState is ConnectionState.CloseOnExit)
                {
                    if (TransactionHelper.IsInTransactionMode)
                        CurrentDataReader = TransactionHelper.ExecuteReader((DatabaseHelper)this.MemberwiseClone());
                    else
                        CurrentDataReader = CurrentCommand.ExecuteReader(CommandBehavior.CloseConnection);
                }
                else
                {
                    if (TransactionHelper.IsInTransactionMode)
                        CurrentDataReader = TransactionHelper.ExecuteReader((DatabaseHelper)this.MemberwiseClone());
                    else
                        CurrentDataReader = CurrentCommand.ExecuteReader();
                }
    
    			
				LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime); // return the amount of time it took to execute
    			LastExecutedSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentCommand);
    
    			executionResult.WasSuccessful = true;
                executionResult.Result = CurrentDataReader;
            }
            catch (Exception ex)
            {
    			executionResult.WasSuccessful = false;
                ProcessException(ex);
            }
            finally
            {
                // Revision: MWO - 4-18-2013
                // Added sql statement logging 
                LogSQLStatementsIfNecessary(CurrentCommand);
    
                CurrentCommand.Parameters.Clear();
            }
    
            return executionResult;
        }
    
    	public async Task<ExecutionResult<DbDataReader>> ExecuteReaderAsync(string spName)
    	{
    		return await ExecuteReaderAsync(spName, CommandType.StoredProcedure, ConnectionState.CloseOnExit);
    	}
    
    	public async Task<ExecutionResult<DbDataReader>> ExecuteReaderAsync(string sqlStatement, CommandType commandType)
    	{
    		return await ExecuteReaderAsync(sqlStatement, commandType, ConnectionState.CloseOnExit);
    	}
    
    	public async Task<ExecutionResult<DbDataReader>> ExecuteReaderAsync(string sqlStatement, CommandType commandType, ConnectionState connectionState)
        {
            if (CurrentCommand is null)
    			throw new NullReferenceException(nameof(CurrentCommand));
    
    		if (CurrentConnection is null)
    			throw new NullReferenceException(nameof(CurrentConnection));
    
    		var executionResult = new ExecutionResult<DbDataReader>();
    
    		CurrentCommand.CommandText = sqlStatement;
            CurrentCommand.CommandType = commandType;
            CurrentCommand.CommandTimeout = CommandTimeOut;
    
            try
            {
                if (!TransactionHelper.IsInTransactionMode && CurrentConnection.State is System.Data.ConnectionState.Closed)
                {
                    await CurrentConnection.OpenAsync();
                }
    
                var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
                if (connectionState is ConnectionState.CloseOnExit)
                {
                    if (TransactionHelper.IsInTransactionMode)
                        CurrentDataReader = await TransactionHelper.ExecuteReaderAsync((DatabaseHelper)this.MemberwiseClone());
                    else
                        CurrentDataReader = await CurrentCommand.ExecuteReaderAsync(CommandBehavior.CloseConnection);
                }
                else
                {
                    if (TransactionHelper.IsInTransactionMode)
                        CurrentDataReader = await TransactionHelper.ExecuteReaderAsync((DatabaseHelper)this.MemberwiseClone());
                    else
                        CurrentDataReader = await CurrentCommand.ExecuteReaderAsync();
                }
    
    			
				LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime); // return the amount of time it took to execute
    			LastExecutedSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentCommand);
    
    			executionResult.WasSuccessful = true;
                executionResult.Result = CurrentDataReader;
            }
            catch (Exception ex)
            {
    			executionResult.WasSuccessful = false;
                ProcessException(ex);
            }
            finally
            {
                // Revision: MWO - 4-18-2013
                // Added sql statement logging 
                LogSQLStatementsIfNecessary(CurrentCommand);
    
                CurrentCommand.Parameters.Clear();
            }
    
            return executionResult;
        }
    	#endregion
    
    	#region ExecuteReader Related Methods (Backup Server)
    
    	public ExecutionResult<DbDataReader> ExecuteReaderOnBackupServer(string spName)
    	{
    		return ExecuteReaderOnBackupServer(spName, CommandType.StoredProcedure, ConnectionState.CloseOnExit);
    	}
    
    	public ExecutionResult<DbDataReader> ExecuteReaderOnBackupServer(string sqlStatement, CommandType commandType)
    	{
    		return ExecuteReaderOnBackupServer(sqlStatement, commandType, ConnectionState.CloseOnExit);
    	}
    
    	public ExecutionResult<DbDataReader> ExecuteReaderOnBackupServer(string sqlStatement, CommandType commandType, ConnectionState connectionState)
    	{
    		if (CurrentBackupCommand is null)
    			throw new NullReferenceException(nameof(CurrentBackupCommand));
    
    		if (CurrentBackupConnection is null)
    			throw new NullReferenceException(nameof(CurrentBackupConnection));
    
    		var executionResult = new ExecutionResult<DbDataReader>();
    
    		CurrentBackupCommand.CommandText = sqlStatement;
    		CurrentBackupCommand.CommandType = commandType;
    		CurrentBackupCommand.CommandTimeout = CommandTimeOut;
    
    		try
    		{
    			if (!TransactionHelper.IsInTransactionMode && CurrentBackupConnection.State is System.Data.ConnectionState.Closed)
    			{
    				CurrentBackupConnection.Open();
    			}
    
    			var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
    			if (connectionState is ConnectionState.CloseOnExit)
    			{
    				if (TransactionHelper.IsInTransactionMode)
    					CurrentBackupDataReader = TransactionHelper.ExecuteReaderOnBackupServer((DatabaseHelper)this.MemberwiseClone());
    				else
    					CurrentBackupDataReader = CurrentBackupCommand.ExecuteReader(CommandBehavior.CloseConnection);
    			}
    			else
    			{
    				if (TransactionHelper.IsInTransactionMode)
    					CurrentBackupDataReader = TransactionHelper.ExecuteReaderOnBackupServer((DatabaseHelper)this.MemberwiseClone());
    				else
    					CurrentBackupDataReader = CurrentBackupCommand.ExecuteReader();
    			}
    
    			
				LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime); // return the amount of time it took to execute
    			LastExecutedBackupSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentBackupCommand);
    
    			executionResult.WasSuccessful = true;
    			executionResult.Result = CurrentBackupDataReader;
    		}
    		catch (Exception ex)
    		{
    			executionResult.WasSuccessful = false;
    			ProcessException(ex);
    		}
    		finally
    		{
    			// Revision: MWO - 4-18-2013
    			// Added sql statement logging 
    			LogSQLStatementsIfNecessary(CurrentBackupCommand);
    
    			CurrentBackupCommand.Parameters.Clear();
    		}
    
    		return executionResult;
    	}
    
    	public async Task<ExecutionResult<DbDataReader>> ExecuteReaderOnBackupServerAsync(string spName)
    	{
    		return await ExecuteReaderOnBackupServerAsync(spName, CommandType.StoredProcedure, ConnectionState.CloseOnExit);
    	}
    
    	public async Task<ExecutionResult<DbDataReader>> ExecuteReaderOnBackupServerAsync(string sqlStatement, CommandType commandType)
    	{
    		return await ExecuteReaderOnBackupServerAsync(sqlStatement, commandType, ConnectionState.CloseOnExit);
    	}
    
    	public async Task<ExecutionResult<DbDataReader>> ExecuteReaderOnBackupServerAsync(string sqlStatement, CommandType commandType, ConnectionState connectionState)
    	{
    		if (CurrentBackupCommand is null)
    			throw new NullReferenceException(nameof(CurrentBackupCommand));
    
    		if (CurrentBackupConnection is null)
    			throw new NullReferenceException(nameof(CurrentBackupConnection));
    
    		var executionResult = new ExecutionResult<DbDataReader>();
    
    		CurrentBackupCommand.CommandText = sqlStatement;
    		CurrentBackupCommand.CommandType = commandType;
    		CurrentBackupCommand.CommandTimeout = CommandTimeOut;
    
    		try
    		{
    			if (!TransactionHelper.IsInTransactionMode && CurrentBackupConnection.State is System.Data.ConnectionState.Closed)
    			{
    				await CurrentBackupConnection.OpenAsync();
    			}
    
    			var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
    			if (connectionState is ConnectionState.CloseOnExit)
    			{
    				if (TransactionHelper.IsInTransactionMode)
    					CurrentBackupDataReader = await TransactionHelper.ExecuteReaderOnBackupServerAsync((DatabaseHelper)this.MemberwiseClone());
    				else
    					CurrentBackupDataReader = await CurrentBackupCommand.ExecuteReaderAsync(CommandBehavior.CloseConnection);
    			}
    			else
    			{
    				if (TransactionHelper.IsInTransactionMode)
    					CurrentBackupDataReader = await TransactionHelper.ExecuteReaderOnBackupServerAsync((DatabaseHelper)this.MemberwiseClone());
    				else
    					CurrentBackupDataReader = await CurrentBackupCommand.ExecuteReaderAsync();
    			}
    
    			
				LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime); // return the amount of time it took to execute
    			LastExecutedBackupSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentBackupCommand);
    
    			executionResult.WasSuccessful = true;
    			executionResult.Result = CurrentBackupDataReader;
    		}
    		catch (Exception ex)
    		{
    			executionResult.WasSuccessful = false;
    			ProcessException(ex);
    		}
    		finally
    		{
    			// Revision: MWO - 4-18-2013
    			// Added sql statement logging 
    			LogSQLStatementsIfNecessary(CurrentBackupCommand);
    
    			CurrentBackupCommand.Parameters.Clear();
    		}
    
    		return executionResult;
    	}
    	#endregion
    
    	// ------------------------
    	// DataSet Related Methods
    	// ------------------------
    
    	#region DataSet Related Methods
    
    	public ExecutionResult<DataSet> ExecuteDataSet(string spName)
        {
            return ExecuteDataSet(spName, CommandType.StoredProcedure, ConnectionState.CloseOnExit);
        }
    
        public ExecutionResult<DataSet> ExecuteDataSet(string sqlStatement, CommandType commandType)
        {
            return ExecuteDataSet(sqlStatement, commandType, ConnectionState.CloseOnExit);
        }
    
        public ExecutionResult<DataSet> ExecuteDataSet(string sqlStatement, CommandType commandType, ConnectionState connectionState)
        {
    		if (CurrentCommand is null)
    			throw new NullReferenceException(nameof(CurrentCommand));
    
    		if (CurrentConnection is null)
    			throw new NullReferenceException(nameof(CurrentConnection));
    
            if (ProviderFactory is null)
                throw new NullReferenceException(nameof(ProviderFactory));
            
            var executionResult = new ExecutionResult<DataSet>(new DataSet());
    
            CurrentCommand.CommandText = sqlStatement;
            CurrentCommand.CommandType = commandType;
            CurrentCommand.CommandTimeout = CommandTimeOut;
    
            var adapter = ProviderFactory.CreateDataAdapter();
            if (adapter is null)
                return executionResult;
    
            adapter.SelectCommand = CurrentCommand;
    
            try
            {
                var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
                if (TransactionHelper.IsInTransactionMode)
                    executionResult.Result = TransactionHelper.ExecuteDataSet(this, adapter);
                else
                    adapter.Fill(executionResult.Result!);
    
    			
				LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime); // return the amount of time it took to execute
    			LastExecutedSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentCommand);
    
    			executionResult.WasSuccessful = true;
            }
            catch (Exception ex)
            {
    			executionResult.WasSuccessful = false;
                ProcessException(ex);
            }
            finally
            {
    
                // Revision: MWO - 4-18-2013
                // Added sql statement logging 
                LogSQLStatementsIfNecessary(CurrentCommand);
    
                CurrentCommand.Parameters.Clear();
                if (connectionState is ConnectionState.CloseOnExit)
                {
                    if (CurrentConnection.State is System.Data.ConnectionState.Open)
                    {
                        CurrentConnection.Close();
                    }
                }
            }
            return executionResult;
        }
    
    	#endregion
    
    	#region DataSet Related Methods (Backup Server)
    
    	public ExecutionResult<DataSet> ExecuteDataSetOnBackupServer(string spName)
    	{
    		return ExecuteDataSetOnBackupServer(spName, CommandType.StoredProcedure, ConnectionState.CloseOnExit);
    	}
    
    	public ExecutionResult<DataSet> ExecuteDataSetOnBackupServer(string sqlStatement, CommandType commandType)
    	{
    		return ExecuteDataSetOnBackupServer(sqlStatement, commandType, ConnectionState.CloseOnExit);
    	}
    
    	public ExecutionResult<DataSet> ExecuteDataSetOnBackupServer(string sqlStatement, CommandType commandType, ConnectionState connectionState)
    	{
    		if (CurrentBackupCommand is null)
    			throw new NullReferenceException(nameof(CurrentBackupCommand));
    
    		if (CurrentBackupConnection is null)
    			throw new NullReferenceException(nameof(CurrentBackupConnection));
    
    		if (BackupProviderFactory is null)
    			throw new NullReferenceException(nameof(BackupProviderFactory));
    
    		var executionResult = new ExecutionResult<DataSet>(new DataSet());
    
    		CurrentBackupCommand.CommandText = sqlStatement;
    		CurrentBackupCommand.CommandType = commandType;
    		CurrentBackupCommand.CommandTimeout = CommandTimeOut;
    
    		var adapter = BackupProviderFactory.CreateDataAdapter();
    		if (adapter is null)
    			return executionResult;
    
    		adapter.SelectCommand = CurrentBackupCommand;
    
    		try
    		{
    			var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
    			if (TransactionHelper.IsInTransactionMode)
    				executionResult.Result = TransactionHelper.ExecuteDataSetOnBackupServer(this, adapter);
    			else
    				adapter.Fill(executionResult.Result!);
    
    			
				LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime); // return the amount of time it took to execute
    			LastExecutedBackupSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentBackupCommand);
    
    			executionResult.WasSuccessful = true;
    		}
    		catch (Exception ex)
    		{
    			executionResult.WasSuccessful = false;
    			ProcessException(ex);
    		}
    		finally
    		{
    
    			// Revision: MWO - 4-18-2013
    			// Added sql statement logging 
    			LogSQLStatementsIfNecessary(CurrentBackupCommand);
    
    			CurrentBackupCommand.Parameters.Clear();
    			if (connectionState is ConnectionState.CloseOnExit)
    			{
    				if (CurrentBackupConnection.State is System.Data.ConnectionState.Open)
    				{
    					CurrentBackupConnection.Close();
    				}
    			}
    		}
    		return executionResult;
    	}
    
    	#endregion
    
    	// --------------
    	// Helper Methods
    	// --------------
    
    	#region Helper Methods
    
    	/// <summary>
    	/// This method determines if an exception should be recorded, records it (if needed) and rethrows the exception.
    	/// </summary>
    	///
    	/// <param name="ex" type="Exception">The exception object</param>
    	/// <param name="rethrowException" type="bool">Should rethrows the exception</param>        
    	/// 
    	///	<remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author				Date			                    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM				Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>
    	public void ProcessException(Exception ex, bool rethrowException = true)
    	{
    		if (ShouldLogErrors)
    		{
    			if (ex is not null)
    			{
    				WriteToLog($"Config File Used: {ConfigurationHelper.ConfigFileUsed}");
    				WriteToLog($"Connection String Used: {this.ConnectionString}");
    				WriteToLog(ex.Message);
    			}
    			else
    				WriteToLog("Exception could not be logged because it was NULL");
    		}
    
    		if (rethrowException)
    			throw ex;   // rethrow error
    	}
    
    	/// <summary>
    	/// This method extracts the user used in connection string.
    	/// </summary>
    	///
    	/// <param name="connectionString" type="string">Connection string.</param>
    	/// 
    	///	<remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author				Date			                    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM				Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>
    	public static string GetUserIdFromConnectionString(string connectionString)
    	{
    		var userName = "Windows Authentication";
    
    		var db = new DbConnectionStringBuilder();
    		db.ConnectionString = connectionString;
    		if (db.ContainsKey("user id"))
    		{
    			userName = db["user id"].ToString() ?? string.Empty;
    		}
    
    		return userName;
    	}
    
    	/// <summary>
    	/// This method extracts the server used in connection string.
    	/// </summary>
    	///
    	/// <param name="connectionString" type="string">Connection string.</param>
    	/// 
    	///	<remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author				Date			                    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM				Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>
    	public static string GetServerFromConnectionString(string connectionString)
    	{
    		if (string.IsNullOrWhiteSpace(connectionString))
    		{
    			return string.Empty;
    		}
    
    		var serverName = string.Empty;
    
    		var db = new DbConnectionStringBuilder();
    		db.ConnectionString = connectionString;
    		if (db.ContainsKey("server"))
    		{
    			serverName = db["server"]?.ToString() ?? string.Empty;
    		}
    		else if (db.ContainsKey("data source"))
    		{
    			serverName = db["data source"]?.ToString() ?? string.Empty;
    		}
    
    		return serverName;
    	}
    
    
    	/// <summary>
    	/// This method extracts the server used in connection string.
    	/// </summary>
    	///
    	/// <param name="connectionString" type="string">Connection string.</param>
    	/// 
    	///	<remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author				Date			                    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM				Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>
    	public static string GetDatabaseNameFromConnectionString(string connectionString)
    	{
    		var databaseName = string.Empty;
    
    		var db = new DbConnectionStringBuilder();
    		db.ConnectionString = connectionString;
    		if (db.ContainsKey("database"))
    		{
    			databaseName = db["database"].ToString() ?? string.Empty;
    		}
    		else if (db.ContainsKey("initial catalog"))
    		{
    			databaseName = db["initial catalog"].ToString() ?? string.Empty;
    		}
    
    		return databaseName;
    	}
    
    	/// <summary>
    	/// This method generates a sequential GUID.
    	/// </summary>
    	///
    	/// <returns>A sequential GUID.</returns>
    	/// 
    	///	<remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author				Date			                    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM				Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>
    	public static Guid GetSequentialGUID()
    	{
    		var newGuid = new Guid();
    		_ = UuidCreateSequential(ref newGuid);
    		return newGuid;
    	}
    
    	/// <summary>
    	/// This method copies the content of one object to another regardless of type.
    	/// </summary>
    	///
    	/// <returns>A number of properties affected.</returns>
    	/// 
    	/// <param name="from" type = "object">The reference to the source object.</param>
    	/// <param name="to" type = "object">The reference to the result pobject.</param>
    	/// <param name="ignoreProperties" type = "string">A simple comma delimited string of properties to ignore when copying.</param>
    	///	<remarks>
    	///	
    	/// <RevisionHistory>
    	/// Author				Date			                    Description
    	/// DLGenerator			1/20/2025 11:24:56 PM				Created function
    	/// 
    	/// </RevisionHistory>
    	/// 
    	/// </remarks>        
    	public static int CopyProperties(object from, object to, string ignoreProperties = "")
        {
            var nCount = 0;
            var dictionary = DictionaryFromType(from);
            ignoreProperties += ",";
    
            var t = to.GetType();
            var props = t.GetProperties();
            foreach (var prop in props)
            {
                try
                {
                    if (ignoreProperties.ToLower().IndexOf(prop.Name.ToLower() + ",") < 0)
                    {
                        if (dictionary.ContainsKey(prop.Name))
                            prop.SetValue(to, dictionary[prop.Name], null);
                        nCount++;
                    }
                }
                catch (Exception)
                {
                }
            }
            return nCount;
        }
    
        private static Dictionary<string, object> DictionaryFromType(object atype)
        {
            if (atype is null)
                return new Dictionary<string, object>();
            var t = atype.GetType();
            var props = t.GetProperties();
            var dict = new Dictionary<string, object>();
            foreach (var prp in props)
            {
                var value = prp.GetValue(atype, new object[] { });
                dict.Add(prp.Name, value);
            }
            return dict;
        }
    
        public static void SetShouldUseBackupServer(bool? shouldUseBackup)
        {
    		_shouldUseBackupServer = shouldUseBackup;
        }
    
        public static bool? GetShouldUseBackupServer()
        {
            return _shouldUseBackupServer;
        }
    
    	#endregion
		
		#region Tables Methods
		
		public ExecutionResult<List<TableColumnMetadata>> GetTablesAndColumnsMetadata()
		{
		    return GetTablesAndColumnsMetadata(ConnectionState.CloseOnExit);
		}
		public ExecutionResult<List<TableColumnMetadata>> GetTablesAndColumnsMetadata(ConnectionState connectionState)
		{
		    if (CurrentConnection is null)
		        throw new NullReferenceException(nameof(CurrentConnection));
		
		    if (CurrentCommand is null)
		        throw new NullReferenceException(nameof(CurrentCommand));
		
		    var executionResult = new ExecutionResult<List<TableColumnMetadata>>();
		    var metadataList = new List<TableColumnMetadata>();
		
		    try
		    {
		        var tableNames = GetTables(connectionState);
		
		        foreach (var tableName in tableNames)
		        {
		            metadataList.AddRange(GetColumns(tableName, connectionState));
		        }
		        executionResult.WasSuccessful = true;
		        executionResult.Result = metadataList;
		
		    }
		    catch (Exception ex)
		    {
		        executionResult.WasSuccessful = false;
		        ProcessException(ex);
		    }
		    finally
		    {
		        LogSQLStatementsIfNecessary(CurrentCommand);
		        
		        CurrentCommand.Parameters.Clear();
		        
		    }
		    return executionResult;
		}
		
		private List<string> GetTables(ConnectionState connectionState)
		{
		    if (CurrentConnection is null)
		        throw new NullReferenceException(nameof(CurrentConnection));
		
		    if (CurrentCommand is null)
		        throw new NullReferenceException(nameof(CurrentCommand));
		
		    var tableNames = new List<string>();
		
		    Type connectionType = CurrentConnection.GetType();
		    string? _providerName = connectionType.Namespace;
		    //.var configurationInfo = ConfigurationHelper.GetInfo();
		    //.string _providerName = configurationInfo.ProviderName;
		
		    if (!TransactionHelper.IsInTransactionMode && CurrentConnection.State is System.Data.ConnectionState.Closed)
		    {
		        CurrentConnection.Open();
		    }
		    try
		    {
		        var schemaTables = CurrentConnection.GetSchema("Tables");
		        foreach (DataRow row in schemaTables.Rows)
		        {
		            string tableName = row["TABLE_NAME"].ToString();
		            tableNames.Add(tableName);
		        }
		    }
		    catch
		    {
		        string query = _providerName switch
		        {
		            PROVIDER_SQL_SERVER_CLIENT => "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE';",
		            PROVIDER_POSTGRES_CLIENT => "SELECT table_name FROM information_schema.tables WHERE table_schema = 'public';",
		            PROVIDER_ORACLE_CLIENT => "SELECT table_name FROM user_tables;",
		            PROVIDER_SQLITE_CLIENT => "SELECT name FROM sqlite_master WHERE type='table';",
		            "Microsoft.Data.Sqlite" => "SELECT name FROM sqlite_master WHERE type='table';",
		            PROVIDER_ODBC_CLIENT => "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES;",
		            PROVIDER_OLEDB_CLIENT => "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='TABLE';",
		            _ => throw new NotSupportedException("The provider is not supported.")
		        };
		
		        CurrentCommand.CommandText = query;
		
		        var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
		        if (connectionState is ConnectionState.CloseOnExit)
		        {
		            if (TransactionHelper.IsInTransactionMode)
		                CurrentDataReader = TransactionHelper.ExecuteReader((DatabaseHelper)this.MemberwiseClone());
		            else
		                CurrentDataReader = CurrentCommand.ExecuteReader(CommandBehavior.CloseConnection);
		        }
		        else
		        {
		            if (TransactionHelper.IsInTransactionMode)
		                CurrentDataReader = TransactionHelper.ExecuteReader((DatabaseHelper)this.MemberwiseClone());
		            else
		                CurrentDataReader = CurrentCommand.ExecuteReader();
		        }
		
		        LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);// return the amount of time it took to execute
		        LastExecutedSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentCommand);
		
		        using (var reader = CurrentDataReader)
		        {
		            while (reader.Read())
		            {
		                tableNames.Add(reader.GetString(0));
		            }
		        }
		    }
		    return tableNames;
		}
		
		private List<TableColumnMetadata> GetColumns(string tableName, ConnectionState connectionState)
		{
		    if (CurrentConnection is null)
		        throw new NullReferenceException(nameof(CurrentConnection));
		
		    if (CurrentCommand is null)
		        throw new NullReferenceException(nameof(CurrentCommand));
		
		    var columns = new List<TableColumnMetadata>();
		
		    if (!TransactionHelper.IsInTransactionMode && CurrentConnection.State is System.Data.ConnectionState.Closed)
		    {
		        CurrentConnection.Open();
		    }
		    try
		    {
		        DataTable columnsSchema = CurrentConnection.GetSchema("Columns", new string[] { null, null, tableName });
		        foreach (DataRow row in columnsSchema.Rows)
		        {
		            var columnMetadata = new TableColumnMetadata
		            {
		                TableName = tableName,
		                ColumnName = row["COLUMN_NAME"].ToString(),
		                DataType = row["DATA_TYPE"].ToString(),
		                CharacterMaximumLength = row["CHARACTER_MAXIMUM_LENGTH"] != DBNull.Value ? Convert.ToInt32(row["CHARACTER_MAXIMUM_LENGTH"]) : (int?)null,
		                ColumnDefault = row["COLUMN_DEFAULT"] != DBNull.Value ? row["COLUMN_DEFAULT"].ToString() : null
		            };
		            columns.Add(columnMetadata);
		        }
		    }
		    catch
		    {
		        string query = GetColumnsQuery(tableName);
		        CurrentCommand.CommandText = query;
		        var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
		        if (connectionState is ConnectionState.CloseOnExit)
		        {
		            if (TransactionHelper.IsInTransactionMode)
		                CurrentDataReader = TransactionHelper.ExecuteReader((DatabaseHelper)this.MemberwiseClone());
		            else
		                CurrentDataReader = CurrentCommand.ExecuteReader(CommandBehavior.CloseConnection);
		        }
		        else
		        {
		            if (TransactionHelper.IsInTransactionMode)
		                CurrentDataReader = TransactionHelper.ExecuteReader((DatabaseHelper)this.MemberwiseClone());
		            else
		                CurrentDataReader = CurrentCommand.ExecuteReader();
		        }
		        
		
		        LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);// return the amount of time it took to execute
		        LastExecutedSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentCommand);
		
		        using (var reader = CurrentDataReader)
		        {
		            while (reader.Read())
		            {
		                var columnMetadata = new TableColumnMetadata
		                {
		                    TableName = tableName,
		                    ColumnName = reader.GetString(0),
		                    DataType = reader.GetString(1),
		                    CharacterMaximumLength = reader.IsDBNull(2) ? null : (int?)reader.GetInt32(2),
		                    ColumnDefault = reader.IsDBNull(3) ? null : reader.GetString(3)
		                };
		                columns.Add(columnMetadata);
		            }
		        }
		    }
		    return columns;
		}
		private string GetColumnsQuery(string tableName)
		{
		    if (CurrentConnection is null)
		        throw new NullReferenceException(nameof(CurrentConnection));
		    Type connectionType = CurrentConnection.GetType();
		    string? _providerName = connectionType.Namespace;
		    //.var configurationInfo = ConfigurationHelper.GetInfo();
		    //.string _providerName = configurationInfo.ProviderName;
		
		    return _providerName switch
		    {
		        PROVIDER_SQL_SERVER_CLIENT => $"SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, COLUMN_DEFAULT FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{tableName}';",
		        PROVIDER_POSTGRES_CLIENT => $"SELECT column_name, data_type, character_maximum_length, column_default FROM information_schema.columns WHERE table_name = '{tableName}';",
		        PROVIDER_ORACLE_CLIENT => $"SELECT column_name, data_type, data_length AS CHARACTER_MAXIMUM_LENGTH, data_default AS COLUMN_DEFAULT FROM user_tab_columns WHERE table_name = '{tableName.ToUpper()}';",
		        PROVIDER_SQLITE_CLIENT => $"PRAGMA table_info({tableName});",
		        "Microsoft.Data.Sqlite" => $"PRAGMA table_info({tableName});",
		        PROVIDER_ODBC_CLIENT => $"SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, COLUMN_DEFAULT FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{tableName}';",
		        PROVIDER_OLEDB_CLIENT => $"SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, COLUMN_DEFAULT FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{tableName}';",
		        _ => throw new NotSupportedException("The provider is not supported.")
		    };
		}
		
		#endregion
		
		#region Views Methods

		public ExecutionResult<List<ViewMetadata>> GetViews()
		{
		    return GetViews(ConnectionState.CloseOnExit);
		}
		public ExecutionResult<List<ViewMetadata>> GetViews(ConnectionState connectionState)
		{
		    if (CurrentConnection is null)
		        throw new NullReferenceException(nameof(CurrentConnection));
		
		    if (CurrentCommand is null)
		        throw new NullReferenceException(nameof(CurrentCommand));
		
		    var executionResult = new ExecutionResult<List<ViewMetadata>>();
		    var metadataList = new List<ViewMetadata>();
		
		    Type connectionType = CurrentConnection.GetType();
		    string? _providerName = connectionType.Namespace;
		    //.var configurationInfo = ConfigurationHelper.GetInfo();
		    //.string _providerName = configurationInfo.ProviderName;
		
		    
		    if (!TransactionHelper.IsInTransactionMode && CurrentConnection.State is System.Data.ConnectionState.Closed)
		    {
		        CurrentConnection.Open();
		    }
		
		    try
		    {
		        DataTable viewsSchema = GetViewsSchema(_providerName);
		        foreach (DataRow row in viewsSchema.Rows)
		        {
		            string viewName = row["TABLE_NAME"].ToString();
		            metadataList.Add(new ViewMetadata { ViewName = viewName });
		        }
		        executionResult.WasSuccessful = true;
		        executionResult.Result = metadataList;
		    }
		    catch
		    {
		        string query = GetViewsQuery(_providerName);
		
		        CurrentCommand.CommandText = query;
		        //.CurrentCommand.CommandType = CommandType.Text;
		        //.CurrentCommand.CommandTimeout = CommandTimeOut;
		        
		        try
		        {
		            var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
		            if (connectionState is ConnectionState.CloseOnExit)
		            {
		                if (TransactionHelper.IsInTransactionMode)
		                    CurrentDataReader = TransactionHelper.ExecuteReader((DatabaseHelper)this.MemberwiseClone());
		                else
		                    CurrentDataReader = CurrentCommand.ExecuteReader(CommandBehavior.CloseConnection);
		            }
		            else
		            {
		                if (TransactionHelper.IsInTransactionMode)
		                    CurrentDataReader = TransactionHelper.ExecuteReader((DatabaseHelper)this.MemberwiseClone());
		                else
		                    CurrentDataReader = CurrentCommand.ExecuteReader();
		            }
		            
		            LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);// return the amount of time it took to execute
		            LastExecutedSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentCommand);
		
		            while (CurrentDataReader.Read())
		            {
		                var viewMetadata = new ViewMetadata
		                {
		                    ViewName = CurrentDataReader.GetString(0),
		
		                };
		                metadataList.Add(viewMetadata);
		            }
		            executionResult.WasSuccessful = true;
		            executionResult.Result = metadataList;
		
		            
		        }
		        catch (Exception ex)
		        {
		            executionResult.WasSuccessful = false;
		            ProcessException(ex);
		        }
		        
		    }
		    finally
		    {
		        LogSQLStatementsIfNecessary(CurrentCommand);
		
		        CurrentCommand.Parameters.Clear();
		    }
		
		
		
		    return executionResult;
		}
		private DataTable GetViewsSchema(string providerName)
		{
		    if (CurrentConnection is null)
		        throw new NullReferenceException(nameof(CurrentConnection));
		
		    if (providerName == PROVIDER_SQL_SERVER_CLIENT || providerName == PROVIDER_ODBC_CLIENT || providerName == PROVIDER_OLEDB_CLIENT)
		    {
		        return CurrentConnection.GetSchema("Views");
		    }
		    else if (providerName == PROVIDER_POSTGRES_CLIENT)
		    {
		        return CurrentConnection.GetSchema("Tables", new string[] { null, "public", null, "VIEW" });
		    }
		    else if (providerName == PROVIDER_ORACLE_CLIENT)
		    {
		        return CurrentConnection.GetSchema("Views");
		    }
		    else
		    {
		        throw new NotSupportedException("The provider is not supported for GetSchema views.");
		    }
		}
		private string GetViewsQuery(string _providerName)
		{
		    return _providerName switch
		    {
		        PROVIDER_SQL_SERVER_CLIENT =>
		            "SELECT TABLE_NAME, VIEW_DEFINITION FROM INFORMATION_SCHEMA.VIEWS;",
		        PROVIDER_POSTGRES_CLIENT =>
		            "SELECT table_name, view_definition FROM information_schema.views WHERE table_schema = 'public';",
		        PROVIDER_ORACLE_CLIENT =>
		            "SELECT view_name, text FROM user_views;",
		        PROVIDER_SQLITE_CLIENT =>
		            "SELECT name AS view_name, sql AS view_definition FROM sqlite_master WHERE type='view';",
		        "Microsoft.Data.Sqlite" =>
		            "SELECT name AS view_name, sql AS view_definition FROM sqlite_master WHERE type='view';",
		        PROVIDER_ODBC_CLIENT =>
		            "SELECT TABLE_NAME, VIEW_DEFINITION FROM INFORMATION_SCHEMA.VIEWS;",
		        PROVIDER_OLEDB_CLIENT =>
		            "SELECT TABLE_NAME, VIEW_DEFINITION FROM INFORMATION_SCHEMA.VIEWS;",
		        _ => throw new NotSupportedException("The provider is not supported.")
		    };
		}
		#endregion
		
		#region Triggers Methods

		public ExecutionResult<List<TriggerMetadata>> GetTriggersMetadata()
		{
		    return GetTriggersMetadata(ConnectionState.CloseOnExit);
		}
		public ExecutionResult<List<TriggerMetadata>> GetTriggersMetadata(ConnectionState connectionState)
		{
		    if (CurrentConnection is null)
		        throw new NullReferenceException(nameof(CurrentConnection));
		
		    if (CurrentCommand is null)
		        throw new NullReferenceException(nameof(CurrentCommand));
		
		    var executionResult = new ExecutionResult<List<TriggerMetadata>>();
		    var metadataList = new List<TriggerMetadata>();
		
		    if (!TransactionHelper.IsInTransactionMode && CurrentConnection.State is System.Data.ConnectionState.Closed)
		    {
		        CurrentConnection.Open();
		    }
		
		    try
		    {
		        DataTable? triggersSchema = null;
		        // Providers such as SQL Server may not directly support fetching trigger metadata using GetSchema.
		        triggersSchema = CurrentConnection.GetSchema("Triggers");
		
		        if (triggersSchema != null)
		        {
		            foreach (DataRow row in triggersSchema.Rows)
		            {
		                metadataList.Add(new TriggerMetadata
		                {
		                    TriggerName = row["TRIGGER_NAME"].ToString(),
		                    TriggerType = row["ACTION_TIMING"]?.ToString()
		                });
		            }
		        }
		        else
		        {
		            // with query
		        }
		        executionResult.WasSuccessful = true;
		        executionResult.Result = metadataList;
		    }
		    catch
		    {
		        string query = GetTriggersQuery();
		
		        CurrentCommand.CommandText = query;
		        CurrentCommand.CommandType = CommandType.Text;
		        CurrentCommand.CommandTimeout = CommandTimeOut;
		
		        try
		        {
		            if (connectionState is ConnectionState.CloseOnExit)
		            {
		                if (TransactionHelper.IsInTransactionMode)
		                    CurrentDataReader = TransactionHelper.ExecuteReader((DatabaseHelper)this.MemberwiseClone());
		                else
		                    CurrentDataReader = CurrentCommand.ExecuteReader(CommandBehavior.CloseConnection);
		            }
		            else
		            {
		                if (TransactionHelper.IsInTransactionMode)
		                    CurrentDataReader = TransactionHelper.ExecuteReader((DatabaseHelper)this.MemberwiseClone());
		                else
		                    CurrentDataReader = CurrentCommand.ExecuteReader();
		            }
		
		            LastExecutedSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentCommand);
		
		            while (CurrentDataReader.Read())
		            {
		                var triggerMetadata = new TriggerMetadata
		                {
		                    TriggerName = CurrentDataReader.GetString(0),
		                    TriggerType = CurrentDataReader.IsDBNull(1) ? null : CurrentDataReader.GetString(1),
		                };
		                metadataList.Add(triggerMetadata);
		            }
		            executionResult.WasSuccessful = true;
		            executionResult.Result = metadataList;
		        }
		        catch (Exception ex)
		        {
		            executionResult.WasSuccessful = false;
		            ProcessException(ex);
		        }
		
		    }
		
		    finally
		    {
		        LogSQLStatementsIfNecessary(CurrentCommand);
		
		        CurrentCommand.Parameters.Clear();
		    }
		
		    return executionResult;
		}
		
		private string GetTriggersQuery()
		{
		    if (CurrentConnection is null)
		        throw new NullReferenceException(nameof(CurrentConnection));
		
		    Type connectionType = CurrentConnection.GetType();
		    string? _providerName = connectionType.Namespace;
		    //.var configurationInfo = ConfigurationHelper.GetInfo();
		    //.string _providerName = configurationInfo.ProviderName;
		
		    return _providerName switch
		    {
		        PROVIDER_SQL_SERVER_CLIENT =>
		            "SELECT t.name AS TriggerName, s.name AS SchemaName, p.name AS TableName, m.definition AS TriggerDefinition " +
		            "FROM sys.triggers t " +
		            "JOIN sys.objects p ON t.parent_id = p.object_id " +
		            "JOIN sys.schemas s ON p.schema_id = s.schema_id " +
		            "JOIN sys.sql_modules m ON t.object_id = m.object_id;",
		        PROVIDER_POSTGRES_CLIENT =>
		            "SELECT tgname, (CASE WHEN tgtype & 2 <> 0 THEN 'BEFORE' ELSE 'AFTER' END) AS event_time, pg_catalog.pg_get_triggerdef(t.oid) FROM pg_trigger t JOIN pg_class c ON t.tgrelid = c.oid WHERE NOT tgisinternal;",
		        PROVIDER_ORACLE_CLIENT =>
		            "SELECT trigger_name, triggering_event, trigger_type, trigger_body FROM user_triggers;",
		        PROVIDER_SQLITE_CLIENT =>
		            "SELECT name, type, sql FROM sqlite_master WHERE type = 'trigger';",
		        "Microsoft.Data.Sqlite" =>
		            "SELECT name, type, sql FROM sqlite_master WHERE type = 'trigger';",
		        PROVIDER_ODBC_CLIENT =>
		            // Generic query if applicable: adjust if connecting to specific database types.
		            "SELECT TRIGGER_NAME, EVENT_OBJECT_TABLE, ACTION_STATEMENT FROM INFORMATION_SCHEMA.TRIGGERS;",
		        PROVIDER_OLEDB_CLIENT =>
		            // Similar to ODBC: may require specific adjustments depending on the connected system.
		            "SELECT TRIGGER_NAME, EVENT_OBJECT_TABLE, ACTION_STATEMENT FROM INFORMATION_SCHEMA.TRIGGERS;",
		        _ => throw new NotSupportedException("The provider is not supported.")
		    };
		}
		#endregion
		
		#region StoredProcedure Methods
		public ExecutionResult<List<StoredProcedureMetadata>> GetStoredProceduresMetadata()
		{
		    return GetStoredProceduresMetadata(ConnectionState.CloseOnExit);
		}
		public ExecutionResult<List<StoredProcedureMetadata>> GetStoredProceduresMetadata(ConnectionState connectionState)
		{
		    if (CurrentConnection is null)
		        throw new NullReferenceException(nameof(CurrentConnection));
		
		    if (CurrentCommand is null)
		        throw new NullReferenceException(nameof(CurrentCommand));
		
		    var executionResult = new ExecutionResult<List<StoredProcedureMetadata>>();
		    var metadataList = new List<StoredProcedureMetadata>();
		
		    // SQLite doesn't support stored procedures, but you can retrieve user-defined functions if any
		
		    if (!TransactionHelper.IsInTransactionMode && CurrentConnection.State is System.Data.ConnectionState.Closed)
		    {
		        CurrentConnection.Open();
		    }
		    try
		    {
		        DataTable? proceduresSchema = null;
		        proceduresSchema = CurrentConnection.GetSchema("Procedures");
		
		        if (proceduresSchema != null)
		        {
		            foreach (DataRow row in proceduresSchema.Rows)
		            {
		                metadataList.Add(new StoredProcedureMetadata
		                {
		                    ProcedureName = row["ROUTINE_NAME"].ToString(),
		                });
		            }
		            executionResult.WasSuccessful = true;
		            executionResult.Result = metadataList;
		        }
		        else
		        { 
		            // with query
		        }
		    }
		    catch
		    {
		        try
		        {
		            string query = GetStoredProcedureQuery();
		
		            CurrentCommand.CommandText = query;
		            CurrentCommand.CommandType = CommandType.Text;
		            CurrentCommand.CommandTimeout = CommandTimeOut;
		
		            var startTime = System.Diagnostics.Stopwatch.GetTimestamp();
		            if (connectionState is ConnectionState.CloseOnExit)
		            {
		                if (TransactionHelper.IsInTransactionMode)
		                    CurrentDataReader = TransactionHelper.ExecuteReader((DatabaseHelper)this.MemberwiseClone());
		                else
		                    CurrentDataReader = CurrentCommand.ExecuteReader(CommandBehavior.CloseConnection);
		            }
		            else
		            {
		                if (TransactionHelper.IsInTransactionMode)
		                    CurrentDataReader = TransactionHelper.ExecuteReader((DatabaseHelper)this.MemberwiseClone());
		                else
		                    CurrentDataReader = CurrentCommand.ExecuteReader();
		            }
		
		            LastExecutedSQLTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);// return the amount of time it took to execute
		            LastExecutedSQL = SQLLoggingHelper.DatabaseCommandAsTSQL(CurrentCommand);
		
		            while (CurrentDataReader.Read())
		            {
		                var procedureMetadata = new StoredProcedureMetadata
		                {
		                    ProcedureName = CurrentDataReader.GetString(0),
		                };
		                metadataList.Add(procedureMetadata);
		            }
		            executionResult.WasSuccessful = true;
		            executionResult.Result = metadataList;
		        }
		        catch (Exception ex)
		        {
		            executionResult.WasSuccessful = false;
		            ProcessException(ex);
		        }
		    }        
		
		    finally
		    {
		        LogSQLStatementsIfNecessary(CurrentCommand);
		
		        CurrentCommand.Parameters.Clear();
		    }
		
		    return executionResult;
		}
		
		private string GetStoredProcedureQuery()
		{
		    if (CurrentConnection is null)
		        throw new NullReferenceException(nameof(CurrentConnection));
		
		    Type connectionType = CurrentConnection.GetType();
		    string? _providerName = connectionType.Namespace;
		    //.var configurationInfo = ConfigurationHelper.GetInfo();
		    //.string _providerName = configurationInfo.ProviderName;
		
		    return _providerName switch
		    {
		        PROVIDER_SQL_SERVER_CLIENT =>
		            "SELECT SPECIFIC_NAME, ROUTINE_DEFINITION FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_TYPE='PROCEDURE';",
		        PROVIDER_POSTGRES_CLIENT =>
		            "SELECT proname, prosrc FROM pg_proc p JOIN pg_namespace n ON p.pronamespace = n.oid WHERE n.nspname = 'public';",
		        PROVIDER_ORACLE_CLIENT =>
		            "SELECT OBJECT_NAME, OBJECT_TYPE FROM USER_OBJECTS WHERE OBJECT_TYPE = 'PROCEDURE';",
		        PROVIDER_SQLITE_CLIENT =>
		            // SQLite doesn't support stored procedures, but you can retrieve user-defined functions if any
		            "SELECT name FROM sqlite_master WHERE type='table' AND name='sqlite_functions';",
		        "Microsoft.Data.Sqlite" =>
		            // SQLite doesn't support stored procedures, but you can retrieve user-defined functions if any
		            "SELECT name FROM sqlite_master WHERE type='table' AND name='sqlite_functions';",
		        PROVIDER_ODBC_CLIENT =>
		            // Assuming ODBC can connect to a system with stored procedure support; use INFORMATION_SCHEMA
		            "SELECT SPECIFIC_NAME, ROUTINE_DEFINITION FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_TYPE='PROCEDURE';",
		        PROVIDER_OLEDB_CLIENT =>
		            // Similar approach as for ODBC since it depends on the connected database
		            "SELECT SPECIFIC_NAME, ROUTINE_DEFINITION FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_TYPE='PROCEDURE';",
		        _ => throw new NotSupportedException("The provider is not supported.")
		    };
		}
		#endregion

    }
    
    #region Internal Classes
    
    /// <summary>
    /// This class provides the functionality to log sql statements and stored procedure
    /// calls to a text for debugging and logging purposes.
    /// </summary>
    internal static class SQLLoggingHelper
    {
    
        public enum LoggingStyle
        {
            Compact = 0,
            Detailed = 1,
            Both = 2
        }
    
        public static string SQL_Compact_Log_FileName = "SQL Compact Log File.txt";
        public static string SQL_Detail_Log_FileName = "SQL Detail Log File.txt";
    
        private static SingletonLogWriter _singletonLogWriter = SingletonLogWriter.Instance;
    
    
        /// <summary>
        /// This method will take a Database parameter and convert it to a proper
        /// value for a SQL statement.
        /// </summary>
        ///
        /// <param name="dp" type = "DbParameter">The generic database parameter to convert.</param>
        ///
        ///	<remarks>
        ///	
        /// <RevisionHistory>
        /// Author			      	  	Date		            Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        public static string ParameterValueFormattedForSQLStatement(DbParameter dp)
        {
            var returnValue = string.Empty;
    
            switch (dp.DbType)
            {
                case DbType.AnsiString:
                case DbType.AnsiStringFixedLength:
                case DbType.String:
                case DbType.StringFixedLength:
                case DbType.Guid:
                case DbType.Time:
                case DbType.Xml:
                case DbType.Date:
                case DbType.DateTime:
                case DbType.DateTime2:
                case DbType.DateTimeOffset:
                    if (dp.Value is not null)
                        returnValue = "'" + dp.Value.ToString()!.Replace("'", "''") + "'";
                    else
                        returnValue = "NULL";
                    break;
    
                // bit can null, 0, or 1
                case DbType.Boolean:
                    var answer = string.Empty;
    
                    if (dp.Value is null)
                        answer = "0";
                    else
                    {
                        var bitValue = 0;
                        int.TryParse(dp.Value.ToString(), out bitValue);
                        answer = bitValue.ToString();
                    }
    
                    returnValue = answer;
    
                    //returnValue = (sp.Value.ToBooleanOrDefault(false)) ? "1" : "0";
                    break;
    
                default:
                    returnValue = dp.Value!.ToString()!.Replace("'", "''");
                    break;
            }
    
            return returnValue;
        }
    
        /// <summary>
        /// This method will take a DbCommand object format and log it based upon
        /// it's command text, parameter names, and parameter values.
        /// </summary>
        ///
        /// <param name="cmd" type = "DbCommand">The DbCommand to format and log.</param>
        ///
        ///	<remarks>
        ///	
        /// <RevisionHistory>
        /// Author			      	  	Date		            Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        public static void LogSQLStatement(DbCommand cmd, LoggingStyle style)
        {
    
            if (cmd.CommandText is not null && cmd.CommandText.Length > 0)
            {
    
                if (style is LoggingStyle.Detailed)
                {
                    LogDetailedSQLStatement(cmd, SQL_Detail_Log_FileName);
                }
                else if (style is LoggingStyle.Compact)
                {
                    LogCompactSQLStatement(cmd, SQL_Compact_Log_FileName);
                }
                else
                {
                    LogDetailedSQLStatement(cmd, SQL_Detail_Log_FileName);
                    LogCompactSQLStatement(cmd, SQL_Compact_Log_FileName);
                }
            }
        }
    
        private static void LogCompactSQLStatement(DbCommand cmd, string compactFileName)
        {
            var textToRecord = cmd.CommandText;
    
            // determine if if the command text is standard in-line SQL with parameters (ex: Select * from Employee where lastname = '@lastname'
            // and if so we replace those with the actual value.  if this is not embedded sql with parameters then it must be a stored proc
            // so concat those parameters and values separately
    
            if (textToRecord.Contains("@"))
            {
                foreach (DbParameter p in cmd.Parameters)
                {
                    textToRecord = textToRecord.Replace(p.ParameterName, ParameterValueFormattedForSQLStatement(p));
                }
            }
            else
            {
                foreach (DbParameter p in cmd.Parameters)
                {
                    textToRecord += $" {p.ParameterName} = {ParameterValueFormattedForSQLStatement(p)},";
                }
    
                textToRecord = textToRecord.Remove(textToRecord.Length - 1);  //remove last comma
    
            }
    
            // Record to a local file.            
            _singletonLogWriter.WriteText(textToRecord + System.Environment.NewLine, compactFileName);
        }
    
        private static void LogDetailedSQLStatement(DbCommand cmd, string detailedFileName)
        {
    
            var msg = new StringBuilder();
            var textToRecord = string.Empty;
            var maxLengthOfaLineOfText = 0;
    
            textToRecord = string.Format("\r\nRecorded @:\t{0}", DateTime.Now.ToString("MMMM dd, yyyy hh:mm:ss tt"));
            maxLengthOfaLineOfText = (textToRecord.Length > maxLengthOfaLineOfText) ? textToRecord.Length : maxLengthOfaLineOfText;
            msg.AppendLine(textToRecord);
    
            textToRecord = string.Format("Database:\t{0}", cmd.Connection!.Database);
            maxLengthOfaLineOfText = (textToRecord.Length > maxLengthOfaLineOfText) ? textToRecord.Length : maxLengthOfaLineOfText;
            msg.AppendLine(textToRecord);
    
            textToRecord = string.Format("Statement:\t{0}", cmd.CommandText);
            maxLengthOfaLineOfText = (textToRecord.Length > maxLengthOfaLineOfText) ? textToRecord.Length : maxLengthOfaLineOfText;
            msg.AppendLine(textToRecord);
            msg.AppendLine("Paramters:");
    
            foreach (DbParameter p in cmd.Parameters)
            {
                textToRecord = string.Format("\t\t{0}: {1}", p.ParameterName, p.Value!.ToString());
                msg.AppendLine(textToRecord);
                maxLengthOfaLineOfText = (textToRecord.Length > maxLengthOfaLineOfText) ? textToRecord.Length : maxLengthOfaLineOfText;
            }
    
            // We have built the contents of the actual message so lets letter box it
            msg.Insert(0, new string('*', maxLengthOfaLineOfText + 10));
            msg.AppendLine(new string('*', maxLengthOfaLineOfText + 10));
    
            // Record to a local file.
            _singletonLogWriter.WriteText(textToRecord + System.Environment.NewLine, detailedFileName);
    
            msg.Clear();
        }
    
        public static void LogSQLStatement(DbCommand cmd)
        {
            LogSQLStatement(cmd, LoggingStyle.Detailed);
        }
    
        public static string DatabaseCommandAsTSQL(DbCommand cmd, bool includeUseDatabaseName = true)
        {
            var sql = new StringBuilder();
            var isFirstParam = true;
    
    		if (includeUseDatabaseName)
    			sql.AppendLine("use " + cmd.Connection!.Database + ";");
    
            switch (cmd.CommandType)
            {
                case CommandType.StoredProcedure:
                    sql.AppendLine("declare @return_value int;");
    
                    foreach (DbParameter dp in cmd.Parameters)
                    {
                        if ((dp.Direction is ParameterDirection.InputOutput) || (dp.Direction is ParameterDirection.Output))
                        {
                            sql.Append("declare " + dp.ParameterName + "\t" + dp.DbType.ToString() + "\t= ");
    
                            sql.AppendLine(((dp.Direction is ParameterDirection.Output) ? "null" : ParameterValueFormattedForSQLStatement(dp)) + ";");
    
                        }
                    }
    
                    sql.AppendLine("exec [" + cmd.CommandText + "]");
    
                    foreach (DbParameter dp in cmd.Parameters)
                    {
                        if (dp.Direction is not ParameterDirection.ReturnValue)
                        {
                            sql.Append(isFirstParam ? "\t" : "\t, ");
    
                            if (isFirstParam) isFirstParam = false;
    
                            if (dp.Direction is ParameterDirection.Input)
                                sql.AppendLine(dp.ParameterName + " = " + ParameterValueFormattedForSQLStatement(dp));
                            else
    
                                sql.AppendLine(dp.ParameterName + " = " + dp.ParameterName + " output");
                        }
                    }
                    sql.AppendLine(";");
    
                    sql.AppendLine("select 'Return Value' = convert(varchar, @return_value);");
    
                    foreach (SqlParameter sp in cmd.Parameters)
                    {
                        if ((sp.Direction is ParameterDirection.InputOutput) || (sp.Direction is ParameterDirection.Output))
                        {
                            sql.AppendLine("select '" + sp.ParameterName + "' = convert(varchar, " + sp.ParameterName + ");");
                        }
                    }
                    break;
                case CommandType.Text:
                    sql.AppendLine(cmd.CommandText);
                    break;
            }
    
            return sql.ToString();
        }
    }
    
    /// <summary>
    /// This class allows us to define our connection string once and reuse it
    /// across calls to the database, basically a caching mechanism.
    /// </summary>
    internal static class ConfigurationHelper
    {
        private static ConnectionInfo _connectionInfo = new();
    
        public static string ConfigFileUsed { get; private set; } = string.Empty;
    
        internal struct ConnectionInfo
        {
            public string ConnectionString;
            public string ProviderName;
            public string BackupConnectionString;
            public string BackupProviderName;
        }
    
    	public static bool IsConnectionStringLoaded()
    	{
    		return _connectionInfo.ConnectionString is not null && _connectionInfo.ConnectionString.Length > 0;
    	}
    
    	public static ConnectionInfo GetInfo()
        {
            return GetInfo(string.Empty);
        }
    
        public static ConnectionInfo GetInfo(string configFileAndPath)
        {
    
            if (_connectionInfo.ConnectionString is not null)
            {
                // if the connection information has already been retrieved
                // then return it so we don't have to read the config file 
                // again.
                return _connectionInfo;
            }
            else
            {
                // Our static variable is empty so we need to find our config
                // file (or use what was passed in) and load the appropriate 
                // connection string and provider.  For web apps, the config file
                // could exist as the 'web.config' but for windows apps, it would 
                // app.config where 'app' is replaced with the name of the actual
                // application executable name.
                try
                {
                    var isJsonFile = false;
    
                    if (configFileAndPath.Trim().Length is 0)
                    {
                        // If the file does not exist then try and find one...
                        if (!System.IO.File.Exists(configFileAndPath))
                        {
                            // First, we will look for the default Ignyte data layer generator config file
                            // The 'app' portion of the name will change to match the name of the application.
                            configFileAndPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Assembly.GetEntryAssembly()?.GetName().Name + ".dll.config");
    
                            // If the file still cannot be found, then it could be using it's own appsettings.json file.  
                            // The 'app' portion of the name will need to be changed to match the name of the application.
                            if (File.Exists(configFileAndPath) is false)
                            {
                                var appSettingsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
                                var devSettingsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.Development.json");
                                var prodSettingsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.Production.json");
    
                                if (File.Exists(appSettingsFile) || File.Exists(devSettingsFile) || File.Exists(prodSettingsFile))
                                {
                                    isJsonFile = true;
                                }
                            }
    
                            if (!isJsonFile)
                            {
                                // If the file still does not exists, then we might be dealing with a web application
                                // which will store it's settings in the web.config file.
                                if (File.Exists(configFileAndPath) is false)
                                    configFileAndPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "web.config");
    
                                // If the file still cannot be found, then it could be using it's own app.config file.  
                                // The 'app' portion of the name will need to be changed to match the name of the application.
                                if (File.Exists(configFileAndPath) is false)
                                    configFileAndPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Assembly.GetEntryAssembly()?.GetName().Name + ".exe.config");
    
                                // If the file still cannot be found, then it could be using it's own app.config file.  
                                // The 'app' portion of the name will need to be changed to match the name of the application.
                                if (File.Exists(configFileAndPath) is false)
                                    configFileAndPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Assembly.GetEntryAssembly()?.GetName().Name + ".config");
    
                                // Finally, we will look for the default Ignyte data layer generator config file
                                // in the bin directory of the application's base directory.  If it is
                                // not there, we will look in the root directory.
                                if (File.Exists(configFileAndPath) == false)
                                    configFileAndPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory + "bin", "DLG.DataLayer.config");
                                if (File.Exists(configFileAndPath) == false)
                                    configFileAndPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DLG.DataLayer.config");
                            }
                        }
                    }
    
                    // Make sure the file exists.
                    if (System.IO.File.Exists(configFileAndPath) || isJsonFile)
                    {
                        ConfigFileUsed = configFileAndPath;
    
                        if (isJsonFile)
                        {
                            var configurationBuilder = new ConfigurationBuilder();
                            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
                            configurationBuilder.AddJsonFile(path, true);
                            path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.Development.json");
                            configurationBuilder.AddJsonFile(path, true);
                            path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.Production.json");
                            configurationBuilder.AddJsonFile(path, true);
    
    
                            var root = configurationBuilder.Build();
    
                            var keyToUse = root.GetSection("ConnectionStringToUse").Value ?? DatabaseHelper.DEFAULT_CONNECTION_STRING_KEY_NAME;
                            var backupKeyToUse = root.GetSection("BackupConnectionStringToUse").Value ?? string.Empty;
    
                            _connectionInfo.ConnectionString = root.GetConnectionString(keyToUse) ?? string.Empty;
                            _connectionInfo.ProviderName = "System.Data.SqlClient";
    
                            if (backupKeyToUse.Length > 0)
                            {
    							_connectionInfo.BackupConnectionString = root.GetConnectionString(backupKeyToUse) ?? string.Empty;
    							_connectionInfo.BackupProviderName = "System.Data.SqlClient";
    						}
                        }
                        else
                        {
                            var fileMap = new ExeConfigurationFileMap();
                            var keyToUse = string.Empty;
                            var backupKeyToUse = string.Empty;
    
                            fileMap.ExeConfigFilename = configFileAndPath;
                            var configFile = ConfigurationManager.OpenMappedExeConfiguration(fileMap, ConfigurationUserLevel.None);
    
                            keyToUse = configFile.AppSettings.Settings["ConnectionStringToUse"].Value;
                            backupKeyToUse = configFile.AppSettings.Settings["BackupConnectionStringToUse"] is null ? string.Empty : configFile.AppSettings.Settings["BackupConnectionStringToUse"].Value;
    
                            _connectionInfo.ConnectionString = configFile.ConnectionStrings.ConnectionStrings[keyToUse].ConnectionString;
                            _connectionInfo.ProviderName = configFile.ConnectionStrings.ConnectionStrings[keyToUse].ProviderName;
    
                            _connectionInfo.BackupConnectionString = backupKeyToUse.Length > 0 && configFile.ConnectionStrings.ConnectionStrings[backupKeyToUse] is not null ? configFile.ConnectionStrings.ConnectionStrings[backupKeyToUse].ConnectionString : string.Empty;
                            _connectionInfo.BackupProviderName = _connectionInfo.BackupConnectionString.Length > 0 ? configFile.ConnectionStrings.ConnectionStrings[backupKeyToUse].ProviderName : string.Empty;
    
                            bool shouldUseBackupServer = DatabaseHelper.GetShouldUseBackupServer() ?? false;
    
                            if (ConfigurationManager.AppSettings["ShouldUseBackupServer"] is not null)
                            {
                                shouldUseBackupServer = ConfigurationManager.AppSettings["ShouldUseBackupServer"]!.Equals("true", StringComparison.OrdinalIgnoreCase);
    						}
    
                            DatabaseHelper.SetShouldUseBackupServer(shouldUseBackupServer);
    						
    						
    						
                        }
                    }
                    else
                    {
                        throw new ConfigurationErrorsException();
                    }
    
                }
                catch (ConfigurationErrorsException ex)
                {
                    // determine if the data access config file even exists as
                    // this might be the problem.
    
                    if (!System.IO.File.Exists(configFileAndPath))
                    {
                        throw new System.IO.FileNotFoundException("The data access configuration file (" + configFileAndPath + ") was not found.  Please copy this file to the same location as the Generic Data Access DLL.", ex);
                    }
                    else
                    {
                        throw;
                    }
    
                }
                catch (Exception)
                {
                    throw;
                }
    
                return _connectionInfo;
            }
    
        }
    }
    
    
    /// <summary>
    /// A Logging class implementing the Singleton and Producer/Consumer design patterns.
    /// </summary>
    internal class SingletonLogWriter
    {
    
        struct LogItem
        {
            public DateTime DateAndTime;
            public string TextToWrite;
            public string FileNameAndPath;
        }
    
        // This approach ensures that only one instance is created and only when the instance is needed.  
        // Also, the variable is declared to be volatile to ensure that assignment to the instance variable completes before the 
        // instance variable can be accessed.  Lastly, this approach uses a syncRoot instance to lock on, rather than locking 
        // on the type itself, to avoid deadlocks.
        private static volatile SingletonLogWriter? instance = null;
        private static object syncRoot = new();
        //private static string _defaultFolderName            = DateTime.Now.ToString("yyyyMMdd");  // ex: 20190115
    
        private readonly ConcurrentQueue<LogItem> _inputMainQueue = new();
        private readonly ConcurrentDictionary<string, ConcurrentQueue<LogItem>> threadDictionary = new();
    
        private bool isComplete = false;
    
    
        #region Constructor/Destructor
    
        private SingletonLogWriter()
        {
            // process the queue and write entries from a background thread.
            var consumerTask = new Task(ProcessMainQueue);
            consumerTask.Start();
        }
    
        ~SingletonLogWriter()
        {
            isComplete = true;
        }
    
        #endregion
    
        #region Properties
    
        /// <summary>
        /// The default file name used if a file name is not provided.
        /// </summary>
        public string DefaultLogFileName
        {
            get
            {
                return $"{(System.Reflection.Assembly.GetEntryAssembly() ?? System.Reflection.Assembly.GetExecutingAssembly()).GetName().Name}.txt";
            }
        }
    
        /// <summary>
        /// The default log file folder where the files will be written.
        /// </summary>
        public string DefaultLogFolderName
        {
            get
            {
                return DateTime.Now.ToString("yyyyMMdd");  // ex: 20190115
            }
        }
    
        public string DefaultLogFolderLocation
        {
            get
            {
                return Path.GetDirectoryName((System.Reflection.Assembly.GetEntryAssembly() ?? System.Reflection.Assembly.GetExecutingAssembly()).Location) + $"\\Logs\\";
            }
        }
    
        /// <summary>
        /// The default path where the log folder is located.
        /// </summary>
        public string DefaultLoggingFullPath
        {
            get
            {
                var s = $"{DefaultLogFolderLocation}\\{DefaultLogFolderName}\\";
                return s;
            }
        }
        #endregion
    
        #region Methods (Private)
    
        private void ProcessMainQueue()
        {
            while (!isComplete)
            {
                // take each entry on the Queue and write it to a text file.
                while (_inputMainQueue.Count > 0)
                {
                    var li = new LogItem();
                    if (_inputMainQueue.TryDequeue(out li) is true)
                    {
                        var path = li.FileNameAndPath;
    
                        if (threadDictionary.ContainsKey(path))
                        {
                            // the que and thread already exist in the dictionary for handling writes to this file so just add it to
                            // the appropriate queue.
    
                            var queForSpecificFile = threadDictionary[path];
    
                            queForSpecificFile.Enqueue(li);
    
    
                        }
                        else
                        {
                            // this entry is being written to a new file that is not in our dictionary
                            // which means it has not been defined yet, so add it to its own queue and process on a background thread.
    
                            var newQueue = new ConcurrentQueue<LogItem>();
    
                            newQueue.Enqueue(li);  // add this files entry to be written to disk and create its own processing queue.
    
                            if (threadDictionary.TryAdd(li.FileNameAndPath, newQueue))
                            {
    
                                Task.Factory.StartNew(() => ProcessAQueue(newQueue), TaskCreationOptions.LongRunning);
    
                            }
                            else
                            {
                                // failed to add so throw an exception
                                throw new Exception("Failed to add a log entry to the thread dictionary.");
                            }
                        }
                    }
    
                    //WriteEntriesToDisk();
                    //Console.WriteLine($"Items left to log...{_inputQueue.Count}");
                }
    
                Thread.Sleep(100);  //sleep for 100 milliseconds
            }
    
            //Console.WriteLine("CLEAN UP DONE!");
        }
    
        private void ProcessAQueue(ConcurrentQueue<LogItem> theQ)
        {
            while (!isComplete)
            {
                // take each entry on the Queue and write it to a text file.
                while (theQ.Count > 0)
                {
                    WriteOneEntryInQueueToDisk(theQ);
                    //Console.WriteLine($"items left to log...{_inputQueue.Count}");
                }
    
                Thread.Sleep(50);  //while waiting for more entries to the queue just sleep for 50 milliseconds
            }
        }
    
        private void WriteOneEntryInQueueToDisk(ConcurrentQueue<LogItem> theQ)
        {
            var li = new LogItem();
            if (theQ.TryDequeue(out li) is true)
            {
                if (li.FileNameAndPath.Length > 0)
                {
                    var directoryName = Path.GetDirectoryName(li.FileNameAndPath);
    
                    if (directoryName?.Length > 0)
                        Directory.CreateDirectory(directoryName);  // create this directory if needed
    
                    using (var fileout = File.AppendText(li.FileNameAndPath))
                    {
                        fileout.AutoFlush = true;
                        fileout.WriteLine($"{li.DateAndTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}:[{Thread.CurrentThread.ManagedThreadId}]\t{li.TextToWrite}");
                    }
                }
                else
                {
                    Directory.CreateDirectory(DefaultLoggingFullPath);
    
                    using (var fileout = File.AppendText(DefaultLoggingFullPath + DefaultLogFileName))
                    {
                        fileout.AutoFlush = true;
                        fileout.WriteLine($"{li.DateAndTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}:[{Thread.CurrentThread.ManagedThreadId}]\t{li.TextToWrite}");
                    }
                }
            }
        }
    
        #endregion
    
        #region Methods (Public)
    
        public void WriteText(string data)
        {
            WriteText(data, string.Empty);
        }
    
        public void WriteText(string data, string fileNameAndPath)
        {
            var li = new LogItem
            {
    			DateAndTime = DateTime.Now,
                TextToWrite = data,
                FileNameAndPath = fileNameAndPath
            };
    
            _inputMainQueue.Enqueue(li);
        }
    
        public void Flush()
        {
            Thread.Sleep(1000);  // allows our background thread time to process any remaining items in the queue.
        }
    
        public static SingletonLogWriter Instance
        {
            get
            {
                if (instance is null)
                {
                    lock (syncRoot)
                    {
                        if (instance is null)
                            instance = new SingletonLogWriter();
                    }
                }
    
                return instance;
            }
        }
    
        #endregion
    
    }
    
    #region Transaction Helper Class
    
    public static class TransactionHelper
    {
        private static AsyncLocal<IsolationLevel> _isolationLevel = new();
    
        private static AsyncLocal<DatabaseHelper> _databaseHelper = new();
    
        private static AsyncLocal<bool> isInTransactionMode = new();
    
        public static IsolationLevel TransactionIsolationLevel
        {
            get
            {
                return _isolationLevel.Value;
            }
            set
            {
                _isolationLevel.Value = value;
            }
        }
        public static DatabaseHelper DatabaseHelper
        {
            get
            {
                return _databaseHelper.Value!;
            }
            set
            {
    			_databaseHelper.Value = value;
            }
        }
        public static bool IsInTransactionMode
        {
            get
            {
                return isInTransactionMode.Value;
            }
            set
            {
    			isInTransactionMode.Value = value;
            }
        }
    
        /// <summary>
        /// Marks the beginning of a transaction.
        /// </summary>
        ///
        ///	<remarks>
        ///	
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        public static void BeginTransaction()
        {
            BeginTransaction(IsolationLevel.ReadCommitted);
        }
    
        /// <summary>
        /// Marks the beginning of a transaction.
        /// </summary>
        ///
        /// <param name="isolationLevel" type="IsolationLevel">The locking level in which to run this transaction.</param>
        /// 
        ///	<remarks>
        ///	
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        public static void BeginTransaction(IsolationLevel isolationLevel)
        {
    		TransactionIsolationLevel = isolationLevel;
    
    		DatabaseHelper = new DatabaseHelper();
    
    		DatabaseHelper.BeginTransaction(TransactionIsolationLevel);
    
    		IsInTransactionMode = true;
        }
    
        /// <summary>
        /// Commits a transaction.
        /// </summary>
        ///
        ///	<remarks>
        ///	
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        public static void CommitTransaction()
        {
            DatabaseHelper.CommitTransaction();
    
            DatabaseHelper.Dispose();
    		DatabaseHelper = new();
    		IsInTransactionMode = false;
        }
    
        /// <summary>
        /// Rolls back and clears a transaction.
        /// </summary>
        ///
        ///	<remarks>
        ///	
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			1/20/2025 11:24:56 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        public static void RollbackTransaction()
        {
            DatabaseHelper.RollbackTransaction();
    
            DatabaseHelper.Dispose();
    		DatabaseHelper = new();
    		IsInTransactionMode = false;
        }
    
        /// <summary>
        /// Copies the command from source database helper to internal transaction helper database helper.
        /// </summary>
        /// <param name="dbh"></param>
        /// <exception cref="NullReferenceException"></exception>
        private static void PrepareCommand(DatabaseHelper dbh)
        {
    		if (dbh.CurrentCommand is null)
    			throw new NullReferenceException(nameof(dbh.CurrentCommand));
    
            //Primary Server
    		DatabaseHelper.CurrentCommand = dbh.CurrentCommand;
    		DatabaseHelper.CurrentCommand.Connection = DatabaseHelper.CurrentConnection;
            DatabaseHelper.CurrentCommand.Transaction = DatabaseHelper.CurrentTransaction;
    
            //Backup Server
            if (DatabaseHelper.ShouldUseBackupServer && dbh.CurrentBackupCommand is not null)
            {
    			DatabaseHelper.CurrentBackupCommand = dbh.CurrentBackupCommand;
    			DatabaseHelper.CurrentBackupCommand.Connection = DatabaseHelper.CurrentBackupConnection;
                DatabaseHelper.CurrentBackupCommand.Transaction = DatabaseHelper.CurrentBackupTransaction;
    		}
        }
    
    	/// <summary>
    	/// Relay ExecuteScalar call through TransactionHelper DatabaseHelper instance.
    	/// </summary>
    	/// <param name="dbh"></param>
    	/// <returns></returns>
    	internal static object? ExecuteScalar(DatabaseHelper dbh)
        {
            PrepareCommand(dbh);
            return DatabaseHelper.CurrentCommand!.ExecuteScalar(); //TODO: Figure out if we need to include backup server implementation here or if that will be done in the database helper methods
        }
    
    	/// <summary>
    	/// Relay ExecuteScalarAsync call through TransactionHelper DatabaseHelper instance.
    	/// </summary>
    	/// <param name="dbh"></param>
    	/// <returns></returns>
    	internal static async Task<object?> ExecuteScalarAsync(DatabaseHelper dbh)
        {
            PrepareCommand(dbh);
            return await DatabaseHelper.CurrentCommand!.ExecuteScalarAsync();
        }
    
    	/// <summary>
    	/// Relay ExecuteScalar call through TransactionHelper DatabaseHelper instance.
    	/// </summary>
    	/// <param name="dbh"></param>
    	/// <returns></returns>
    	internal static object? ExecuteScalarOnBackupServer(DatabaseHelper dbh)
    	{
    		PrepareCommand(dbh);
    		return DatabaseHelper.CurrentBackupCommand!.ExecuteScalar(); //TODO: Figure out if we need to include backup server implementation here or if that will be done in the database helper methods
    	}
    
    	/// <summary>
    	/// Relay ExecuteScalarAsync call through TransactionHelper DatabaseHelper instance.
    	/// </summary>
    	/// <param name="dbh"></param>
    	/// <returns></returns>
    	internal static async Task<object?> ExecuteScalarOnBackupServerAsync(DatabaseHelper dbh)
    	{
    		PrepareCommand(dbh);
    		return await DatabaseHelper.CurrentBackupCommand!.ExecuteScalarAsync();
    	}
    
    	/// <summary>
    	/// Relay ExecuteReader call through TransactionHelper DatabaseHelper instance.
    	/// </summary>
    	/// <param name="dbh"></param>
    	/// <returns></returns>
    	internal static DbDataReader ExecuteReader(DatabaseHelper dbh)
        {
            PrepareCommand(dbh);
            return DatabaseHelper.CurrentCommand!.ExecuteReader();
        }
    
    	/// <summary>
    	/// Relay ExecuteReaderAsync call through TransactionHelper DatabaseHelper instance.
    	/// </summary>
    	/// <param name="dbh"></param>
    	/// <returns></returns>
    	internal async static Task<DbDataReader> ExecuteReaderAsync(DatabaseHelper dbh)
        {
            PrepareCommand(dbh);
            return await DatabaseHelper.CurrentCommand!.ExecuteReaderAsync();
        }
    
    	/// <summary>
    	/// Relay ExecuteReader call through TransactionHelper DatabaseHelper instance.
    	/// </summary>
    	/// <param name="dbh"></param>
    	/// <returns></returns>
    	internal static DbDataReader ExecuteReaderOnBackupServer(DatabaseHelper dbh)
    	{
    		PrepareCommand(dbh);
    		return DatabaseHelper.CurrentBackupCommand!.ExecuteReader();
    	}
    
    	/// <summary>
    	/// Relay ExecuteReaderAsync call through TransactionHelper DatabaseHelper instance.
    	/// </summary>
    	/// <param name="dbh"></param>
    	/// <returns></returns>
    	internal async static Task<DbDataReader> ExecuteReaderOnBackupServerAsync(DatabaseHelper dbh)
    	{
    		PrepareCommand(dbh);
    		return await DatabaseHelper.CurrentBackupCommand!.ExecuteReaderAsync();
    	}
    
    	/// <summary>
    	/// Relay ExecuteNonQuery call through TransactionHelper DatabaseHelper instance.
    	/// </summary>
    	/// <param name="dbh"></param>
    	/// <returns></returns>
    	internal static int ExecuteNonQuery(DatabaseHelper dbh)
        {
            PrepareCommand(dbh);
            return DatabaseHelper.CurrentCommand!.ExecuteNonQuery();
        }
    
    	/// <summary>
    	/// Relay ExecuteNonQueryAsync call through TransactionHelper DatabaseHelper instance.
    	/// </summary>
    	/// <param name="dbh"></param>
    	/// <returns></returns>
    	internal static async Task<int> ExecuteNonQueryAsync(DatabaseHelper dbh)
        {
            PrepareCommand(dbh);
            return await DatabaseHelper.CurrentCommand!.ExecuteNonQueryAsync();
        }
    
    	/// <summary>
    	/// Relay ExecuteNonQuery call through TransactionHelper DatabaseHelper instance.
    	/// </summary>
    	/// <param name="dbh"></param>
    	/// <returns></returns>
    	internal static int ExecuteNonQueryOnBackupServer(DatabaseHelper dbh)
    	{
    		PrepareCommand(dbh);
    		return DatabaseHelper.CurrentBackupCommand!.ExecuteNonQuery();
    	}
    
    	/// <summary>
    	/// Relay ExecuteNonQueryAsync call through TransactionHelper DatabaseHelper instance.
    	/// </summary>
    	/// <param name="dbh"></param>
    	/// <returns></returns>
    	internal static async Task<int> ExecuteNonQueryOnBackupServerAsync(DatabaseHelper dbh)
    	{
    		PrepareCommand(dbh);
    		return await DatabaseHelper.CurrentBackupCommand!.ExecuteNonQueryAsync();
    	}
    
    	/// <summary>
    	/// Relay ExecuteDataSet call through TransactionHelper DatabaseHelper instance.
    	/// </summary>
    	/// <param name="dbh"></param>
    	/// <param name="adapter"></param>
    	/// <returns></returns>
    	internal static DataSet ExecuteDataSet(DatabaseHelper dbh, DbDataAdapter adapter)
        {        
            var newDataSet = new DataSet();
    
            if (dbh.CurrentCommand is null)
                throw new NullReferenceException(nameof(dbh.CurrentCommand));
    
            adapter.SelectCommand = dbh.CurrentCommand;
            adapter.SelectCommand.Connection = DatabaseHelper.CurrentConnection;
            adapter.SelectCommand.Transaction = DatabaseHelper.CurrentTransaction;
    
            adapter.Fill(newDataSet);
    
            return newDataSet;
        }
    
    	/// <summary>
    	/// Relay ExecuteDataSet call through TransactionHelper DatabaseHelper instance.
    	/// </summary>
    	/// <param name="dbh"></param>
    	/// <param name="adapter"></param>
    	/// <returns></returns>
    	internal static DataSet ExecuteDataSetOnBackupServer(DatabaseHelper dbh, DbDataAdapter adapter)
    	{
    		var newDataSet = new DataSet();
    
    		if (dbh.CurrentBackupCommand is null)
    			throw new NullReferenceException(nameof(dbh.CurrentBackupCommand));
    
    		adapter.SelectCommand = dbh.CurrentBackupCommand;
    		adapter.SelectCommand.Connection = DatabaseHelper.CurrentBackupConnection;
    		adapter.SelectCommand.Transaction = DatabaseHelper.CurrentBackupTransaction;
    
    		adapter.Fill(newDataSet);
    
    		return newDataSet;
    	}
    }
    
    #endregion
    
    #region ExecutionResult Class
    
    public class ExecutionResult<T>
    {
        public ExecutionResult(T? result = default)
        {
            Result = result;
        }
    
        public bool WasSuccessful { get; set; } = false;
        public T? Result { get; set; } = default;
    }
    
    #endregion
    
	#region TableColumnMetadata class
	public class TableColumnMetadata
	{
	    public string? TableName { get; set; }
	    public string? ColumnName { get; set; }
	    public string? DataType { get; set; }
	    public int? CharacterMaximumLength { get; set; }
	    public string? ColumnDefault { get; set; }
	}
	#endregion
	#region ViewMetadata class
	public class ViewMetadata
	{
	    public string? ViewName { get; set; }
	}
	#endregion
	#region TriggerMetadata class
	public class TriggerMetadata
	{
	    public string? TriggerName { get; set; }
	    public string? TriggerType { get; set; }
	 }
	#endregion
	#region StoredProcedureMetadata class
	public class StoredProcedureMetadata
	{
	    public string? ProcedureName { get; set; }
	 }
	#endregion
	
	#region Query builder
	
	/// <summary>
    /// Sql comparison operators
    /// </summary>
    public enum Operator
    {
        GreaterThan,
        GreaterThanEqual,
        LessThan,
        LessThanEqual,
        NotEquals,
        Like,
        Equal,
    }
    /// <summary>
    /// Sql direction operators
    /// </summary>
    public enum Direction
    {
        Asc,
        Desc
    }
    /// <summary>
    /// Interface for order by statement
    /// </summary>
    public interface IOrderStage
    {
        IOrderStage OrderBy(string column, Direction direction = Direction.Asc);
        Query Build(); // Ends the building process
    }
    /// <summary>
    /// Interface for where statement
    /// </summary>
    public interface IWhereStage : IOrderStage
    {
        ILogicalOperatorStage Where(string column, Operator condition, object value);
    }
    /// <summary>
    /// Interface for logical operation's statements
    /// </summary>
    public interface ILogicalOperatorStage : IOrderStage
    {
        ILogicalOperatorStage And(string column, Operator condition, object value);
        ILogicalOperatorStage Or(string column, Operator condition, object value);
        ILogicalOperatorStage Not(string column, Operator condition, object value);
    }
    /// <summary>
    /// Helper class for query builder
    /// </summary>
    public abstract class QueryBuilderHelper
    {
        // Helper method to format the value correctly for SQL
        public virtual string FormatValue(object value)
        {
            if (value == DBNull.Value)
            {
                return "NULL";
            }
            else if (value is null)
            {
                return "NULL";
            }
            else if (value is string)
            {
                return $"'{EscapeSqlString(value.ToString())}'";
            }
            else if (value is DateTime time)
            {
                return $"'{time:yyyy-MM-dd HH:mm:ss}'";
            }
            else if (value is bool v)
            {
                return v ? "1" : "0";
            }
            else if (value is Guid)
            {
                return $"'{value}'";
            }
            else
            {
                return value.ToString(); // For numeric values, etc.
            }
        }

        // Helper method to escape single quotes in strings for SQL
        public virtual string EscapeSqlString(string value)
        {
            return value.Replace("'", "''");
        }

        public virtual string GetOperatorString(Operator condition)
        {
            return condition switch
            {
                Operator.GreaterThan => ">",
                Operator.LessThan => "<",
                Operator.Like => "LIKE",
                Operator.Equal => "=",
                Operator.LessThanEqual => "<=",
                Operator.GreaterThanEqual => ">=",
                Operator.NotEquals => "<>",
                _ => throw new ArgumentException("Invalid operator")
            };
        }
        public virtual string GetDirectionString(Direction direction)
        {
            return direction switch
            {
                Direction.Asc => "ASC",
                Direction.Desc => "DESC",
                _ => throw new ArgumentException("Invalid operator")
            };
        }
		public virtual string FormatNullCondition(string columnName, string operatorString, object value)
        {
            string formatedCondition = string.Empty;
            if (value is null || value == DBNull.Value)
            {
                if (operatorString.Equals("=", StringComparison.OrdinalIgnoreCase))
                {
                    formatedCondition = $"{columnName} IS NULL";//converting = to IS
                }
                else if (operatorString.Equals("<>", StringComparison.OrdinalIgnoreCase))
                {
                    formatedCondition = $"{columnName} IS NOT NULL";//converting <> to IS NOT
                }
                else
                {
                    throw new ArgumentException("Invalid condition for null value comparison");
                }
            }
            return formatedCondition;
        }
    }
    /// <summary>
    /// Class that implements IWhereStage, IOrderStage interfaces
    /// </summary>
    public class QueryBuilder : QueryBuilderHelper, IWhereStage, IOrderStage
    {
        private readonly Query _query = new Query();

        // Allows OrderBy to be called independently, returns self (fluent chaining)
        public IOrderStage OrderBy(string column, Direction direction = Direction.Asc)
        {
            var directionString = GetDirectionString(direction);
            _query.SetOrderBy(column, directionString);
            return this;
        }

        // When Where is called, transition to LogicalOperatorStage
        public ILogicalOperatorStage Where(string column, Operator condition, object value)
        {
            var operatorString = GetOperatorString(condition);
            string formatedConditionForNull = FormatNullCondition(column, operatorString, value);
            if (!string.IsNullOrEmpty(formatedConditionForNull))
            {
                _query.AddCondition(formatedConditionForNull);
            }
            else
            {
                _query.AddCondition($"[{column}] {operatorString} {FormatValue(value)}");
            }
            return new LogicalOperatorStage(_query);
        }

        // Finalize the query building process
        public Query Build()
        {
            return _query;
        }
    }
    /// <summary>
    /// Class that implements ILogicalOperatorStage interface
    /// </summary>
    public class LogicalOperatorStage : QueryBuilderHelper, ILogicalOperatorStage
    {
        private readonly Query _query;

        public LogicalOperatorStage(Query query)
        {
            _query = query;
        }

        public ILogicalOperatorStage And(string column, Operator condition, object value)
        {
            var operatorString = GetOperatorString(condition);
            string formatedConditionForNull = FormatNullCondition(column, operatorString, value);
            if (!string.IsNullOrEmpty(formatedConditionForNull))
            {
                _query.AddCondition(formatedConditionForNull, "AND");
            }
            else
            {
                _query.AddCondition($"[{column}] {operatorString} {FormatValue(value)}", "AND");
            }
            return this;
        }

        public ILogicalOperatorStage Or(string column, Operator condition, object value)
        {
            var operatorString = GetOperatorString(condition);
            string formatedConditionForNull = FormatNullCondition(column, operatorString, value);
            if (!string.IsNullOrEmpty(formatedConditionForNull))
            {
                _query.AddCondition(formatedConditionForNull, "OR");
            }
            else
            {
                _query.AddCondition($"[{column}] {operatorString} {FormatValue(value)}", "OR");
            }
            return this;
        }
        public ILogicalOperatorStage Not(string column, Operator condition, object value)
        {
            var operatorString = GetOperatorString(condition);
            string formatedConditionForNull = FormatNullCondition(column, operatorString, value);
            if (!string.IsNullOrEmpty(formatedConditionForNull))
            {
                _query.AddCondition(formatedConditionForNull,"NOT");
            }
            else
            {
                _query.AddCondition($"[{column}] {operatorString} {FormatValue(value)}", "NOT");
            }
            return this;
        }

        public IOrderStage OrderBy(string column, Direction direction = Direction.Asc)
        {
            var directionString = GetDirectionString(direction);
            _query.SetOrderBy(column, directionString);
            return this;
        }

        // Finalize the query building process
        public Query Build()
        {
            return _query;
        }
    }
    /// <summary>
    /// Class that build the final sql query
    /// </summary>
    public class Query
    {
        private List<(string Condition, string Operator)> _conditions = new List<(string, string)>();
        private string? _orderBy;

        public void AddCondition(string condition, string logicalOperator = "AND")
        {
            if (_conditions.Count is 0)
            {
                // The first condition should not have an operator before it
                logicalOperator = string.Empty;
            }
            _conditions.Add((condition, logicalOperator));
        }

        public void SetOrderBy(string column, string direction)
        {
            _orderBy = $"[{column}] {direction}";
        }

        public override string ToString()
        {
            // Build the WHERE clause by concatenating conditions with their logical operators
            var whereClause = string.Join(" ", _conditions.Select(c => $"{c.Operator} {c.Condition}".Trim()));

            // Start building the query string
            string query = string.Empty;

            if (!string.IsNullOrWhiteSpace(whereClause))
            {
                query += $"WHERE {whereClause}";
            }

            // Add ORDER BY clause if it exists
            if (!string.IsNullOrEmpty(_orderBy))
            {
                query += $" ORDER BY {_orderBy}";
            }

            return query;
        }
    }
	
#endregion
	
    #endregion
    
    }
