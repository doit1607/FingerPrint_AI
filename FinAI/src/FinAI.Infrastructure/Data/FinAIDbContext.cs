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

    public virtual DbSet<AnswerOption> AnswerOptions { get; set; }

    public virtual DbSet<BlogCategory> BlogCategories { get; set; }

    public virtual DbSet<BlogComment> BlogComments { get; set; }

    public virtual DbSet<BlogPost> BlogPosts { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<PersonalityType> PersonalityTypes { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<Test> Tests { get; set; }

    public virtual DbSet<TestCategory> TestCategories { get; set; }

    public virtual DbSet<TestSession> TestSessions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserAnswer> UserAnswers { get; set; }

    public virtual DbSet<Varkstyle> Varkstyles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=FinAi_DB; Trusted_Connection=SSPI;Encrypt=false;TrustServerCertificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AnswerOption>(entity =>
        {
            entity.HasKey(e => e.OptionId).HasName("PK__AnswerOp__92C7A1FF730CC900");

            entity.HasIndex(e => e.QuestionId, "IX_AnswerOptions_QuestionId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.OptionText).HasMaxLength(500);
            entity.Property(e => e.OptionValue).HasMaxLength(50);
            entity.Property(e => e.ScoreDimension).HasMaxLength(50);

            entity.HasOne(d => d.Question).WithMany(p => p.AnswerOptions)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("FK_AnswerOptions_Questions");
        });

        modelBuilder.Entity<BlogCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__BlogCate__19093A0BC4D31878");

            entity.HasIndex(e => e.CategoryName, "UQ__BlogCate__8517B2E00A1A4D1C").IsUnique();

            entity.HasIndex(e => e.CategorySlug, "UQ__BlogCate__BDD4F1B2FB324582").IsUnique();

            entity.Property(e => e.CategoryName).HasMaxLength(100);
            entity.Property(e => e.CategorySlug).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IconClass).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<BlogComment>(entity =>
        {
            entity.HasKey(e => e.CommentId).HasName("PK__BlogComm__C3B4DFCA2250E3A9");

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
            entity.HasKey(e => e.PostId).HasName("PK__BlogPost__AA1260184F503944");

            entity.HasIndex(e => e.Slug, "UQ__BlogPost__BC7B5FB67F558943").IsUnique();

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

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.MessageId).HasName("PK__Messages__C87C0C9CB79DA495");

            entity.Property(e => e.AttachmentUrl).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Receiver).WithMany(p => p.MessageReceivers)
                .HasForeignKey(d => d.ReceiverId)
                .HasConstraintName("FK_Messages_Receiver");

            entity.HasOne(d => d.Sender).WithMany(p => p.MessageSenders)
                .HasForeignKey(d => d.SenderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Messages_Sender");
        });

        modelBuilder.Entity<PersonalityType>(entity =>
        {
            entity.HasKey(e => e.TypeId).HasName("PK__Personal__516F03B556C3A326");

            entity.HasIndex(e => new { e.CategoryId, e.TypeCode }, "IX_PersonalityTypes_CategoryCode");

            entity.HasIndex(e => new { e.CategoryId, e.TypeCode }, "UQ_PersonalityTypes_Category_Code").IsUnique();

            entity.Property(e => e.ColorCode).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.FamousPersons).HasMaxLength(500);
            entity.Property(e => e.IconClass).HasMaxLength(50);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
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
            entity.HasKey(e => e.QuestionId).HasName("PK__Question__0DC06FACDF1B85DC");

            entity.ToTable(tb => tb.HasTrigger("tr_Questions_UpdateTimestamp"));

            entity.HasIndex(e => e.QuestionCategory, "IX_Questions_Category");

            entity.HasIndex(e => e.IsActive, "IX_Questions_IsActive");

            entity.HasIndex(e => e.TestId, "IX_Questions_TestId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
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
            entity.HasKey(e => e.TokenId).HasName("PK__RefreshT__658FEEEA7BDE271C");

            entity.HasIndex(e => e.Token, "UQ__RefreshT__1EB4F817CD0C7A3F").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Token).HasMaxLength(500);

            entity.HasOne(d => d.User).WithMany(p => p.RefreshTokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_RefreshTokens_Users");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1AA19FD594");

            entity.HasIndex(e => e.RoleName, "UQ__Roles__8A2B6160B3198065").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RoleDescription).HasMaxLength(500);
            entity.Property(e => e.RoleName).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.ServiceId).HasName("PK__Services__C51BB00A60B1CB74");

            entity.HasIndex(e => e.ServiceSlug, "UQ__Services__3AC75D67AAA60CEB").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasDefaultValue("VND");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.IconClass).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ServiceName).HasMaxLength(200);
            entity.Property(e => e.ServiceSlug).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Test>(entity =>
        {
            entity.HasKey(e => e.TestId).HasName("PK__Tests__8CC33160B35B3B9A");

            entity.ToTable(tb => tb.HasTrigger("tr_Tests_UpdateTimestamp"));

            entity.HasIndex(e => e.CategoryId, "IX_Tests_CategoryId");

            entity.HasIndex(e => e.IsActive, "IX_Tests_IsActive");

            entity.HasIndex(e => e.TestSlug, "UQ__Tests__5BEB70A509907CEA").IsUnique();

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
            entity.HasKey(e => e.CategoryId).HasName("PK__TestCate__19093A0B31EBBD2A");

            entity.ToTable(tb => tb.HasTrigger("tr_TestCategories_UpdateTimestamp"));

            entity.HasIndex(e => e.CategoryCode, "UQ__TestCate__371BA9553E15076C").IsUnique();

            entity.HasIndex(e => e.CategoryName, "UQ__TestCate__8517B2E0A454A03C").IsUnique();

            entity.Property(e => e.BannerImageUrl).HasMaxLength(500);
            entity.Property(e => e.CategoryCode).HasMaxLength(50);
            entity.Property(e => e.CategoryName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Icon).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<TestSession>(entity =>
        {
            entity.HasKey(e => e.SessionId).HasName("PK__TestSess__C9F492908FE28105");

            entity.HasIndex(e => e.IsCompleted, "IX_TestSessions_IsCompleted");

            entity.HasIndex(e => e.ResultTypeCode, "IX_TestSessions_ResultType");

            entity.HasIndex(e => e.TestId, "IX_TestSessions_TestId");

            entity.HasIndex(e => e.UserId, "IX_TestSessions_UserId");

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
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C4D153E19");

            entity.ToTable(tb => tb.HasTrigger("tr_Users_UpdateTimestamp"));

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105347C8E5BBF").IsUnique();

            entity.Property(e => e.AvatarUrl).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.RoleId).HasDefaultValue(2);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Roles");
        });

        modelBuilder.Entity<UserAnswer>(entity =>
        {
            entity.HasKey(e => e.AnswerId).HasName("PK__UserAnsw__D4825004F12C65BE");

            entity.HasIndex(e => e.SessionId, "IX_UserAnswers_SessionId");

            entity.HasIndex(e => new { e.SessionId, e.QuestionId }, "UQ_UserAnswers_Session_Question").IsUnique();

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

        modelBuilder.Entity<Varkstyle>(entity =>
        {
            entity.HasKey(e => e.StyleId).HasName("PK__VARKStyl__8AD14640DC3A0295");

            entity.ToTable("VARKStyles");

            entity.Property(e => e.StyleCode).HasMaxLength(1);
            entity.Property(e => e.StyleName).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
