// Nestica.DataAccess/ApplicationDbContextFactory.cs

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Nestica.Data;


// تأكد من أن الـ using ده موجود:
using System.IO;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        // **الآن سنضبط المسار ليكون هو مسار مشروع NesticaWeb.Web**
        IConfigurationRoot configuration = new ConfigurationBuilder()
            // نستخدم Path.Combine لإنشاء مسار مطلق لمجلد المشروع الأساسي
            // EF CLI بتنفذ الأمر من مسار مشروع الـ Startup (Web)
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory()))

            // قراءة ملف appsettings.json من المسار الحالي (الذي هو مسار مشروع Web)
            // يجب أن يكون ملف appsettings.json موجوداً في مجلد الـ Debug/Release الخاص بمشروع Web
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("DefaultConnection string is missing or empty.");
        }

        var builder = new DbContextOptionsBuilder<ApplicationDbContext>();
        builder.UseSqlServer(connectionString);

        return new ApplicationDbContext(builder.Options);
    }
}