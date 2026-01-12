param(
    [string]$MigrationName = "InitialCreate",
    [string]$Project = "Login.csproj",
    [string]$Startup = "Login.csproj"
)

# Ensure LocalDB is running
Write-Output "Checking LocalDB instances..."
$s = & sqllocaldb info | Out-String
if ($s -notmatch "MSSQLLocalDB") {
    Write-Output "MSSQLLocalDB instance not found. Creating and starting MSSQLLocalDB..."
    sqllocaldb create MSSQLLocalDB | Out-Null
}

Write-Output "Starting MSSQLLocalDB..."
sqllocaldb start MSSQLLocalDB | Out-Null

# Ensure dotnet-ef tool is available locally in the repo tools manifest or as a global tool
Write-Output "Ensuring dotnet-ef is available (as local tool run)."
# Create tools manifest if missing
if (-not (Test-Path ".config\dotnet-tools.json")) {
    dotnet new tool-manifest | Out-Null
}

# Install dotnet-ef as local tool if not present
$tools = dotnet tool list --local 2>$null
if ($tools -notmatch "dotnet-ef") {
    dotnet tool install dotnet-ef --local | Out-Null
}

# Ensure EF.Design package is referenced
Write-Output "Ensuring Microsoft.EntityFrameworkCore.Design package is referenced..."
dotnet add $Project package Microsoft.EntityFrameworkCore.Design | Out-Null

# Add migration if not exists
$existing = dotnet tool run dotnet-ef migrations list -p $Project -s $Startup 2>$null | Out-String
if ($existing -notmatch $MigrationName) {
    Write-Output "Adding migration $MigrationName..."
    dotnet tool run dotnet-ef migrations add $MigrationName -p $Project -s $Startup
} else {
    Write-Output "Migration $MigrationName already exists. Skipping add."
}

# Update database using LocalDB connection
$connection = 'Server=(localdb)\\MSSQLLocalDB;Database=NotesManagment;Trusted_Connection=True;'
Write-Output "Updating database using LocalDB..."
dotnet tool run dotnet-ef database update --connection "$connection" -p $Project -s $Startup

Write-Output "Done."
