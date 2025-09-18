//using Microsoft.EntityFrameworkCore.Metadata.Builders;

//namespace Education_Platform.Configuration;

//public class CourseCartoon_videoConfiguration : IEntityTypeConfiguration<CourseCartoon_video>
//{
//    public void Configure(EntityTypeBuilder<CourseCartoon_video> builder)
//    {
//        builder.HasKey(a => new { a.CourseId, a.Lecture });

//        builder.HasOne(a => a.Course)
//            .WithMany(s => s.courseCartoon_Videos)
//            .HasForeignKey(a => a.CourseId)
//            .OnDelete(DeleteBehavior.Cascade);

//        builder.Property(a => a.Cartoon_video)
//            .IsRequired(true);

//    }
//}
