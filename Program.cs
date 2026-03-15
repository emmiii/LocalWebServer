using LocalWebServer.Data;
using LocalWebServer.Extensions;
using Microsoft.EntityFrameworkCore;
using LocalWebServer.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .SetIsOriginAllowed(origin =>
            {
                if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri))
                    return false;

                // Tillåt localhost
                if (uri.Host == "localhost")
                    return true;

                // Tillåt privata IP-adresser (LAN)
                if (System.Net.IPAddress.TryParse(uri.Host, out var ip))
                {
                    return ip.IsPrivate();
                }

                return false;
            })
            .AllowAnyHeader()
            .AllowAnyMethod();

        policy.WithOrigins("http://localhost:5173") // frontend-url
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Let the database be stored in the %ProgramData% folder
var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
var dbFolder = Path.Combine(appDataPath, "LocalIntranet");
if (!Directory.Exists(dbFolder))
{
    Directory.CreateDirectory(dbFolder);
}
var dbPath = Path.Combine(dbFolder, "app.db");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseCors();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.MapGet("/api/messages", async (AppDbContext db) =>
{
    return await db.Messages
        .OrderBy(m => m.CreatedAt)
        .ToListAsync();
});

app.MapPost("/api/addMessage", async (AppDbContext db, AddMessage addMessage) =>
{
    var msg = new Message(addMessage);
    db.Messages.Add(msg);
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.MapDelete("/api/deleteMessage", async (AppDbContext db, long id) =>
{
    var messageToRemove = db.Messages.Where(x => x.Id == id).SingleOrDefault();
    if (messageToRemove is null)
    {
        return Results.BadRequest();
    }
    db.Messages.Remove(messageToRemove);
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.MapGet("/api/getDepartments", async (AppDbContext db) =>
{ 
    return await db.Department
        .OrderBy(m => m.Name)
        .ToListAsync();
});

app.MapPost("/api/addDepartment", async (AppDbContext db, Department department) =>
{
    db.Department.Add(department);
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.MapGet("/api/getStaff", async (AppDbContext db) =>
{
    return await db.Staff
            .Include(s => s.Department)
            .Include(s => s.Skills)
            .ToListAsync();
});

app.MapPost("/api/addStaff", async (AppDbContext db, Staff staff) =>
{
    db.Staff.Add(staff);
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.MapDelete("/api/deleteStaff", async (AppDbContext db, int id) =>
{
    var staffToRemove = db.Staff.Where(x => x.Id == id).SingleOrDefault();
    if (staffToRemove is null)
    {
        return Results.BadRequest();
    }
    db.Staff.Remove(staffToRemove);
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.MapPut("/api/setStaffAvailable", async (AppDbContext db, SetStaffAvailableDTO staff) =>
{
    var staffToUpdate = await db.Staff.FindAsync(staff.Id);
    if (staffToUpdate is null)
    {
        return Results.BadRequest();
    }
    staffToUpdate.Available = staff.Available;
    db.Staff.Update(staffToUpdate);
    await db.SaveChangesAsync();
    return Results.Ok();
});


app.MapGet("/api/getResources", async (AppDbContext db) =>
{
    return await db.Resource
        .OrderBy(m => m.Name)
        .ToListAsync();
});


app.MapGet("/api/getEmergencies", async (AppDbContext db) =>
{
    return await db.Emergency
        .OrderBy(m => m.StartTime)
        .ToListAsync();
});

app.MapPost("/api/populateDatabase", async (AppDbContext db) =>
{
    db.Department.Add(new Department() { Name = "Admin" });
    db.Department.Add(new Department() { Name = "Electrician" });
    db.Department.Add(new Department() { Name = "IT" });
    await db.SaveChangesAsync();
    var department1 = db.Department.Where(x => x.Name.Equals("Admin")).First();
    var department2 = db.Department.Where(x => x.Name.Equals("Electrician")).First();
    var department3 = db.Department.Where(x => x.Name.Equals("IT")).First();

    db.Skill.Add(new Skill()
    {
        Name = "Incident documentation",
        Description = "Can document incidents properly."
    });
    db.Skill.Add(new Skill()
    {
        Name = "Carrying",
        Description = "Can carry heavy objects."
    });
    db.Skill.Add(new Skill()
    {
        Name = "Network diagnos",
        Description = "Can troubleshoot network problems."
    });
    db.Skill.Add(new Skill()
    {
        Name = "Electric engineer",
        Description = "Can fix electrical problems or set up new electrical equipment."
    });
    db.Skill.Add(new Skill()
    {
        Name = "Roll call",
        Description = "Knows all staff and their schedules."
    });
    await db.SaveChangesAsync();
    var skill1 = db.Skill.Where(x => x.Name.Equals("Incident documentation")).First();
    var skill2 = db.Skill.Where(x => x.Name.Equals("Carrying")).First();
    var skill3 = db.Skill.Where(x => x.Name.Equals("Network diagnos")).First();
    var skill4 = db.Skill.Where(x => x.Name.Equals("Electric engineer")).First();
    var skill5 = db.Skill.Where(x => x.Name.Equals("Roll call")).First();

    var staff1 = new Staff()
    {
        Name = "Emma",
        Department = department3,
        Available = false,
        Skills = [skill1, skill3]

    };
    var staff2 = new Staff()
    {
        Name = "Erik",
        Department = department2,
        Available = false,
        Skills = [skill2, skill4]

    };
    var staff3 = new Staff()
    {
        Name = "Sara",
        Department = department1,
        Available = false,
        Skills = [skill1, skill5]

    };
    db.Staff.AddRange([staff1, staff2, staff3]);

    var message1 = new Message() 
    { 
        Title = "Internet is down!",
        Text = "Godmorning staff. The internet is currently down, meaning we can't use slack/teams/outlook for communication. " +
        "Please mark yourself as available in the list and help in the ongoing emergencies as best as you can.",
        CreatedAt = new DateTime(2026, 02, 03, 6, 45, 32)
    };
    var message2 = new Message() 
    { 
        Title = "Printer works",
        Text = "The printer on the second floor works, but you need to use the printer cable. ",
        CreatedAt = new DateTime(2026, 02, 03, 7, 53, 20)
    };
    var message3 = new Message() 
    { 
        Title = "Cake in the kitchen",
        Text = "We celebrated a birthday yesterday and there is some leftover cake in the kitchen. ",
        CreatedAt = new DateTime(2026, 02, 03, 10, 06, 04)
    };
    db.Messages.AddRange([message1, message2, message3]);

    var emergency1 = new Emergency() 
    {
        Title = "Lock problems in schools",
        Description = "As the internet is down and the locks inside the schools were connected to an external service for authentication, " +
        "staff and students are struggling to move around.",
        ActionsTaken = ["Janitor is placed by front door to let students and faculty in. ", 
            "IT technician sent to investigate if overriding the system is possible"],
        StartTime = new DateTime(2026, 02, 03, 8, 32, 01)
    };
    var emergency2 = new Emergency() 
    {
        Title = "Internal phones unavailable at nursing home",
        Description = "The internal phones are currently not working in the Retirement Castle as the " +
        "external phone provider is also experiencing internet problems. ",
        ActionsTaken = ["Receptionist is running to the store to buy some walkie talkies.", 
            "Walkie talkies have been ditributed to one staff member in each section. "],
        StartTime = new DateTime(2026, 02, 03, 9, 16, 21)
    };
    db.Emergency.AddRange([emergency1, emergency2]);
    await db.SaveChangesAsync();

    var resource1 = new Resource() 
    {
        Name = "Walkie talkies",
        Description = "Short range walkie talkies. To temporarily replace communication lines for short distances.",
        Quantity = 18
    };
    var resource2 = new Resource()
    {
        Name = "USB flashdrive",
        Description = "Flashdrives with 5 GB memory. ",
        Quantity = 66
    };
    var resource3 = new Resource()
    {
        Name = "Master key - City Hall",
        Description = "Master key for city hall. Opens all doors.",
        Quantity = 1
    };
    var resource4 = new Resource()
    {
        Name = "Master key - City Library",
        Description = "Master key for the library. Opens all doors.",
        Quantity = 1
    };
    db.Resource.AddRange([resource1, resource2, resource3, resource4]);
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.Run();

