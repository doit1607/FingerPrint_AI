using System;
using System.Collections.Generic;
using FinAI.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace FinAI.Infrastructure.Data;

public partial class FinAIDbContext : DbContext
{
    public FinAIDbContext()
    {
    }

    public FinAIDbContext(DbContextOptions<FinAIDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AnalysisReport> AnalysisReports { get; set; }

    public virtual DbSet<AnswerOption> AnswerOptions { get; set; }

    public virtual DbSet<BlogCategory> BlogCategories { get; set; }

    public virtual DbSet<BlogComment> BlogComments { get; set; }

    public virtual DbSet<BlogPost> BlogPosts { get; set; }

    public virtual DbSet<Career> Careers { get; set; }

    public virtual DbSet<CareerIndustry> CareerIndustries { get; set; }

    public virtual DbSet<FingerprintImage> FingerprintImages { get; set; }

    public virtual DbSet<FingerprintSubmission> FingerprintSubmissions { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<PersonalityType> PersonalityTypes { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<ReportCareerRecommendation> ReportCareerRecommendations { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<SubscriptionHistory> SubscriptionHistories { get; set; }

    public virtual DbSet<Test> Tests { get; set; }

    public virtual DbSet<TestCategory> TestCategories { get; set; }

    public virtual DbSet<TestSession> TestSessions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserAnswer> UserAnswers { get; set; }

    public virtual DbSet<UserSubscription> UserSubscriptions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=FinAi_DB; Trusted_Connection=SSPI;Encrypt=false;TrustServerCertificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AnalysisReport>(entity =>
        {
            entity.HasKey(e => e.ReportId).HasName("PK__Analysis__D5BD4805ECC61BB8");

            entity.HasIndex(e => e.UserId, "IX_AnalysisReports_UserId");

            entity.Property(e => e.ReportId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ReportTitle).HasMaxLength(500);

            entity.HasOne(d => d.FingerprintSubmission).WithMany(p => p.AnalysisReports)
                .HasForeignKey(d => d.FingerprintSubmissionId)
                .HasConstraintName("FK_Reports_Fingerprints");

            entity.HasOne(d => d.TestSession).WithMany(p => p.AnalysisReports)
                .HasForeignKey(d => d.TestSessionId)
                .HasConstraintName("FK_Reports_TestSessions");

            entity.HasOne(d => d.User).WithMany(p => p.AnalysisReports)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reports_Users");
        });

        modelBuilder.Entity<AnswerOption>(entity =>
        {
            entity.HasKey(e => e.OptionId).HasName("PK__AnswerOp__92C7A1FFD5096A76");

            entity.HasIndex(e => e.QuestionId, "IX_AnswerOptions_QuestionId");

            entity.Property(e => e.OptionId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.OptionText).HasMaxLength(500);
            entity.Property(e => e.OptionValue).HasMaxLength(50);
            entity.Property(e => e.ScoreDimension).HasMaxLength(50);

            entity.HasOne(d => d.Question).WithMany(p => p.AnswerOptions)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("FK_AnswerOptions_Questions");
        });

        modelBuilder.Entity<BlogCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__BlogCate__19093A0BD0D9E1E0");

            entity.HasIndex(e => e.CategoryName, "UQ__BlogCate__8517B2E0CE843E47").IsUnique();

            entity.HasIndex(e => e.CategorySlug, "UQ__BlogCate__BDD4F1B2393F572E").IsUnique();

            entity.Property(e => e.CategoryId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CategoryName).HasMaxLength(100);
            entity.Property(e => e.CategorySlug).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<BlogComment>(entity =>
        {
            entity.HasKey(e => e.CommentId).HasName("PK__BlogComm__C3B4DFCAB38C903C");

            entity.Property(e => e.CommentId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Content).HasMaxLength(2000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.ParentComment).WithMany(p => p.InverseParentComment)
                .HasForeignKey(d => d.ParentCommentId)
                .HasConstraintName("FK_BlogComments_ParentComment");

            entity.HasOne(d => d.Post).WithMany(p => p.BlogComments)
                .HasForeignKey(d => d.PostId)
                .HasConstraintName("FK_BlogComments_Posts");

            entity.HasOne(d => d.User).WithMany(p => p.BlogComments)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BlogComments_Users");
        });

        modelBuilder.Entity<BlogPost>(entity =>
        {
            entity.HasKey(e => e.PostId).HasName("PK__BlogPost__AA1260180AFCA22B");

            entity.HasIndex(e => e.CategoryId, "IX_BlogPosts_CategoryId");

            entity.HasIndex(e => e.Slug, "IX_BlogPosts_Slug");

            entity.HasIndex(e => e.Slug, "UQ__BlogPost__BC7B5FB6628752F6").IsUnique();

            entity.Property(e => e.PostId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Excerpt).HasMaxLength(1000);
            entity.Property(e => e.FeaturedImageUrl).HasMaxLength(500);
            entity.Property(e => e.ReadTime).HasMaxLength(50);
            entity.Property(e => e.Slug).HasMaxLength(500);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Draft");
            entity.Property(e => e.Title).HasMaxLength(500);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Author).WithMany(p => p.BlogPosts)
                .HasForeignKey(d => d.AuthorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BlogPosts_Users");

            entity.HasOne(d => d.Category).WithMany(p => p.BlogPosts)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BlogPosts_Categories");
        });

        modelBuilder.Entity<Career>(entity =>
        {
            entity.HasKey(e => e.CareerId).HasName("PK__Careers__A4D2D7F73A06D901");

            entity.Property(e => e.CareerId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.AverageSalary).HasMaxLength(100);
            entity.Property(e => e.CareerName).HasMaxLength(200);

            entity.HasOne(d => d.Industry).WithMany(p => p.Careers)
                .HasForeignKey(d => d.IndustryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Careers_Industries");
        });

        modelBuilder.Entity<CareerIndustry>(entity =>
        {
            entity.HasKey(e => e.IndustryId).HasName("PK__CareerIn__808DEDCCF8A8382C");

            entity.HasIndex(e => e.IndustryCode, "UQ__CareerIn__CCE355A5DE022885").IsUnique();

            entity.Property(e => e.IndustryId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.IndustryCode).HasMaxLength(50);
            entity.Property(e => e.IndustryName).HasMaxLength(200);
        });

        modelBuilder.Entity<FingerprintImage>(entity =>
        {
            entity.HasKey(e => e.ImageId).HasName("PK__Fingerpr__7516F70C8E4F0F7C");

            entity.Property(e => e.ImageId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.ConfidenceScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.FingerCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.PatternType).HasMaxLength(50);

            entity.HasOne(d => d.Submission).WithMany(p => p.FingerprintImages)
                .HasForeignKey(d => d.SubmissionId)
                .HasConstraintName("FK_Images_Submissions");
        });

        modelBuilder.Entity<FingerprintSubmission>(entity =>
        {
            entity.HasKey(e => e.SubmissionId).HasName("PK__Fingerpr__449EE125572DA109");

            entity.HasIndex(e => e.UserId, "IX_FingerprintSubmissions_UserId");

            entity.Property(e => e.SubmissionId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Analyzing");
            entity.Property(e => e.SubmissionType)
                .HasMaxLength(20)
                .HasDefaultValue("2_Fingers");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.User).WithMany(p => p.FingerprintSubmissions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Submissions_Users");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.MessageId).HasName("PK__Messages__C87C0C9C58B85F45");

            entity.Property(e => e.MessageId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.AttachmentUrl).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.GuestSessionId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SenderName).HasMaxLength(100);

            entity.HasOne(d => d.Receiver).WithMany(p => p.MessageReceivers)
                .HasForeignKey(d => d.ReceiverId)
                .HasConstraintName("FK_Messages_Receiver");

            entity.HasOne(d => d.Sender).WithMany(p => p.MessageSenders)
                .HasForeignKey(d => d.SenderId)
                .HasConstraintName("FK_Messages_Sender");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payments__9B556A3881938F4D");

            entity.Property(e => e.PaymentId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasDefaultValue("VND");
            entity.Property(e => e.FailureReason).HasMaxLength(500);
            entity.Property(e => e.PaymentGateway).HasMaxLength(50);
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");
            entity.Property(e => e.TransactionId).HasMaxLength(200);

            entity.HasOne(d => d.Subscription).WithMany(p => p.Payments)
                .HasForeignKey(d => d.SubscriptionId)
                .HasConstraintName("FK_Payments_Subscriptions");

            entity.HasOne(d => d.User).WithMany(p => p.Payments)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_Users");
        });

        modelBuilder.Entity<PersonalityType>(entity =>
        {
            entity.HasKey(e => e.TypeId).HasName("PK__Personal__516F03B5AFFF749F");

            entity.HasIndex(e => new { e.CategoryId, e.TypeCode }, "UQ_PersonalityTypes_Category_Code").IsUnique();

            entity.Property(e => e.TypeId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.FamousPersons).HasMaxLength(500);
            entity.Property(e => e.TypeCode).HasMaxLength(50);
            entity.Property(e => e.TypeName).HasMaxLength(200);
            entity.Property(e => e.TypeNickname).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Category).WithMany(p => p.PersonalityTypes)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PersonalityTypes_Categories");
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__Question__0DC06FACE8A1F106");

            entity.HasIndex(e => e.TestId, "IX_Questions_TestId");

            entity.Property(e => e.QuestionId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsRequired).HasDefaultValue(true);
            entity.Property(e => e.QuestionCategory).HasMaxLength(100);
            entity.Property(e => e.QuestionText).HasMaxLength(1000);
            entity.Property(e => e.QuestionType)
                .HasMaxLength(50)
                .HasDefaultValue("SingleChoice");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Test).WithMany(p => p.Questions)
                .HasForeignKey(d => d.TestId)
                .HasConstraintName("FK_Questions_Tests");
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.TokenId).HasName("PK__RefreshT__658FEEEA474E93EB");

            entity.HasIndex(e => e.Token, "UQ__RefreshT__1EB4F817229ED269").IsUnique();

            entity.Property(e => e.TokenId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Token).HasMaxLength(500);

            entity.HasOne(d => d.User).WithMany(p => p.RefreshTokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_RefreshTokens_Users");
        });

        modelBuilder.Entity<ReportCareerRecommendation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ReportCa__3214EC0709BB8138");

            entity.HasIndex(e => e.ReportId, "IX_ReportCareerRecommendations_ReportId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");

            entity.HasOne(d => d.Career).WithMany(p => p.ReportCareerRecommendations)
                .HasForeignKey(d => d.CareerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Rec_Careers");

            entity.HasOne(d => d.Report).WithMany(p => p.ReportCareerRecommendations)
                .HasForeignKey(d => d.ReportId)
                .HasConstraintName("FK_Rec_Reports");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1A72885A11");

            entity.HasIndex(e => e.RoleName, "UQ__Roles__8A2B61600779587A").IsUnique();

            entity.Property(e => e.RoleId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RoleDescription).HasMaxLength(500);
            entity.Property(e => e.RoleName).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.ServiceId).HasName("PK__Services__C51BB00A9F554BCA");

            entity.HasIndex(e => e.ServiceSlug, "UQ__Services__3AC75D67C9147CF8").IsUnique();

            entity.Property(e => e.ServiceId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasDefaultValue("VND");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ServiceName).HasMaxLength(200);
            entity.Property(e => e.ServiceSlug).HasMaxLength(200);
            entity.Property(e => e.ServiceType).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<SubscriptionHistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PK__Subscrip__4D7B4ABDF8FF1405");

            entity.Property(e => e.HistoryId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Action).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.NewStatus).HasMaxLength(50);
            entity.Property(e => e.OldStatus).HasMaxLength(50);
            entity.Property(e => e.Reason).HasMaxLength(500);

            entity.HasOne(d => d.PerformedByUser).WithMany(p => p.SubscriptionHistories)
                .HasForeignKey(d => d.PerformedByUserId)
                .HasConstraintName("FK_SubscriptionHistory_Users");

            entity.HasOne(d => d.Subscription).WithMany(p => p.SubscriptionHistories)
                .HasForeignKey(d => d.SubscriptionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SubscriptionHistory_Subscriptions");
        });

        modelBuilder.Entity<Test>(entity =>
        {
            entity.HasKey(e => e.TestId).HasName("PK__Tests__8CC33160296ABBC7");

            entity.HasIndex(e => e.CategoryId, "IX_Tests_CategoryId");

            entity.HasIndex(e => e.TestSlug, "UQ__Tests__5BEB70A599A69F1F").IsUnique();

            entity.Property(e => e.TestId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.TestName).HasMaxLength(200);
            entity.Property(e => e.TestSlug).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Category).WithMany(p => p.Tests)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK_Tests_Categories");
        });

        modelBuilder.Entity<TestCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__TestCate__19093A0B0EB3DFBE");

            entity.HasIndex(e => e.CategoryCode, "UQ__TestCate__371BA955A9B5F9D6").IsUnique();

            entity.HasIndex(e => e.CategoryName, "UQ__TestCate__8517B2E0FAA129FA").IsUnique();

            entity.Property(e => e.CategoryId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CategoryCode).HasMaxLength(50);
            entity.Property(e => e.CategoryName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<TestSession>(entity =>
        {
            entity.HasKey(e => e.SessionId).HasName("PK__TestSess__C9F49290AB2D63E8");

            entity.HasIndex(e => e.UserId, "IX_TestSessions_UserId");

            entity.Property(e => e.SessionId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.ResultTypeCode).HasMaxLength(50);
            entity.Property(e => e.StartedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.TotalScore).HasDefaultValue(0);

            entity.HasOne(d => d.Test).WithMany(p => p.TestSessions)
                .HasForeignKey(d => d.TestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TestSessions_Tests");

            entity.HasOne(d => d.User).WithMany(p => p.TestSessions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_TestSessions_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CA4754DA5");

            entity.HasIndex(e => e.Email, "IX_Users_Email");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105340195B46F").IsUnique();

            entity.Property(e => e.UserId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.AvatarUrl).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Roles");
        });

        modelBuilder.Entity<UserAnswer>(entity =>
        {
            entity.HasKey(e => e.AnswerId).HasName("PK__UserAnsw__D482500457F872B2");

            entity.HasIndex(e => e.SessionId, "IX_UserAnswers_SessionId");

            entity.HasIndex(e => new { e.SessionId, e.QuestionId }, "UQ_UserAnswers_Session_Question").IsUnique();

            entity.Property(e => e.AnswerId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.AnsweredAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Question).WithMany(p => p.UserAnswers)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserAnswers_Questions");

            entity.HasOne(d => d.SelectedOption).WithMany(p => p.UserAnswers)
                .HasForeignKey(d => d.SelectedOptionId)
                .HasConstraintName("FK_UserAnswers_Options");

            entity.HasOne(d => d.Session).WithMany(p => p.UserAnswers)
                .HasForeignKey(d => d.SessionId)
                .HasConstraintName("FK_UserAnswers_Sessions");
        });

        modelBuilder.Entity<UserSubscription>(entity =>
        {
            entity.HasKey(e => e.SubscriptionId).HasName("PK__UserSubs__9A2B249D0E90819D");

            entity.Property(e => e.SubscriptionId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.PaidAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);
            entity.Property(e => e.PaymentTransactionId).HasMaxLength(200);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");
            entity.Property(e => e.SubscribedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Service).WithMany(p => p.UserSubscriptions)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserSubscriptions_Services");

            entity.HasOne(d => d.User).WithMany(p => p.UserSubscriptions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserSubscriptions_Users");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
