dotnet add package Microsoft.EntityFrameworkCore.SqlServer -v 10
dotnet add package Microsoft.EntityFrameworkCore.Tools -v 10



dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design --version 10

dotnet tool install -g dotnet-aspnet-codegenerator --version 10

dotnet build
dotnet aspnet-codegenerator controller -name MeetingRoomsController -async -api -m MeetingRoom -dc MeetingRoomContext -outDir Controllers