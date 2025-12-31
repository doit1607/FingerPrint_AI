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

    public virtual DbSet<BlogCategory> BlogCategories { get; set; }

    public virtual DbSet<BlogComment> BlogComments { get; set; }

    public virtual DbSet<BlogPost> BlogPosts { get; set; }

    public virtual DbSet<MbtianswerOption> MbtianswerOptions { get; set; }

    public virtual DbSet<MbtipersonalityType> MbtipersonalityTypes { get; set; }

    public virtual DbSet<Mbtiquestion> Mbtiquestions { get; set; }

    public virtual DbSet<MbtitestSession> MbtitestSessions { get; set; }

    public virtual DbSet<MbtiuserAnswer> MbtiuserAnswers { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=FinAi_DB; Trusted_Connection=SSPI;Encrypt=false;TrustServerCertificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BlogCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__BlogCate__19093A0B58847290");

            entity.ToTable(tb => tb.HasTrigger("tr_BlogCategories_UpdateTimestamp"));

            entity.HasIndex(e => e.CategoryName, "UQ__BlogCate__8517B2E0294590EB").IsUnique();

            entity.HasIndex(e => e.CategorySlug, "UQ__BlogCate__BDD4F1B28F966346").IsUnique();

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
            entity.HasKey(e => e.CommentId).HasName("PK__BlogComm__C3B4DFCA4193ADD0");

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
            entity.HasKey(e => e.PostId).HasName("PK__BlogPost__AA126018340E7F0F");

            entity.ToTable(tb => tb.HasTrigger("tr_BlogPosts_UpdateTimestamp"));

            entity.HasIndex(e => e.Slug, "UQ__BlogPost__BC7B5FB6F97EE25F").IsUnique();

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

        modelBuilder.Entity<MbtianswerOption>(entity =>
        {
            entity.HasKey(e => e.OptionId).HasName("PK__MBTIAnsw__92C7A1FF7A8412F9");

            entity.ToTable("MBTIAnswerOptions");

            entity.HasIndex(e => e.QuestionId, "IX_MBTIAnswerOptions_QuestionId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.OptionText).HasMaxLength(500);
            entity.Property(e => e.OptionValue).HasMaxLength(10);

            entity.HasOne(d => d.Question).WithMany(p => p.MbtianswerOptions)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("FK_MBTIAnswerOptions_Questions");
        });

        modelBuilder.Entity<MbtipersonalityType>(entity =>
        {
            entity.HasKey(e => e.TypeId).HasName("PK__MBTIPers__516F03B554A670F8");

            entity.ToTable("MBTIPersonalityTypes", tb => tb.HasTrigger("tr_MBTIPersonalityTypes_UpdateTimestamp"));

            entity.HasIndex(e => e.TypeCode, "UQ__MBTIPers__3E1CDC7C44252410").IsUnique();

            entity.Property(e => e.ColorCode).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.FamousPersons).HasMaxLength(500);
            entity.Property(e => e.IconClass).HasMaxLength(50);
            entity.Property(e => e.TypeCode).HasMaxLength(10);
            entity.Property(e => e.TypeName).HasMaxLength(100);
            entity.Property(e => e.TypeNickname).HasMaxLength(100);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Mbtiquestion>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__MBTIQues__0DC06FACDBDA8B26");

            entity.ToTable("MBTIQuestions", tb => tb.HasTrigger("tr_MBTIQuestions_UpdateTimestamp"));

            entity.HasIndex(e => e.QuestionCategory, "IX_MBTIQuestions_Category");

            entity.HasIndex(e => e.IsActive, "IX_MBTIQuestions_IsActive");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.QuestionCategory).HasMaxLength(50);
            entity.Property(e => e.QuestionText).HasMaxLength(500);
            entity.Property(e => e.QuestionType)
                .HasMaxLength(20)
                .HasDefaultValue("SingleChoice");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<MbtitestSession>(entity =>
        {
            entity.HasKey(e => e.SessionId).HasName("PK__MBTITest__C9F4929042C000E5");

            entity.ToTable("MBTITestSessions");

            entity.HasIndex(e => e.IsCompleted, "IX_MBTITestSessions_IsCompleted");

            entity.HasIndex(e => e.ResultType, "IX_MBTITestSessions_ResultType");

            entity.HasIndex(e => e.UserId, "IX_MBTITestSessions_UserId");

            entity.Property(e => e.ResultType).HasMaxLength(10);
            entity.Property(e => e.ScoreE).HasDefaultValue(0);
            entity.Property(e => e.ScoreF).HasDefaultValue(0);
            entity.Property(e => e.ScoreI).HasDefaultValue(0);
            entity.Property(e => e.ScoreJ).HasDefaultValue(0);
            entity.Property(e => e.ScoreN).HasDefaultValue(0);
            entity.Property(e => e.ScoreP).HasDefaultValue(0);
            entity.Property(e => e.ScoreS).HasDefaultValue(0);
            entity.Property(e => e.ScoreT).HasDefaultValue(0);
            entity.Property(e => e.StartedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.User).WithMany(p => p.MbtitestSessions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_MBTITestSessions_Users");
        });

        modelBuilder.Entity<MbtiuserAnswer>(entity =>
        {
            entity.HasKey(e => e.AnswerId).HasName("PK__MBTIUser__D4825004D7F58ECB");

            entity.ToTable("MBTIUserAnswers");

            entity.HasIndex(e => e.SessionId, "IX_MBTIUserAnswers_SessionId");

            entity.HasIndex(e => new { e.SessionId, e.QuestionId }, "UQ_MBTIUserAnswers_Session_Question").IsUnique();

            entity.Property(e => e.AnsweredAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Option).WithMany(p => p.MbtiuserAnswers)
                .HasForeignKey(d => d.OptionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MBTIUserAnswers_Options");

            entity.HasOne(d => d.Question).WithMany(p => p.MbtiuserAnswers)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MBTIUserAnswers_Questions");

            entity.HasOne(d => d.Session).WithMany(p => p.MbtiuserAnswers)
                .HasForeignKey(d => d.SessionId)
                .HasConstraintName("FK_MBTIUserAnswers_Sessions");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.MessageId).HasName("PK__Messages__C87C0C9C407DC048");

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

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.TokenId).HasName("PK__RefreshT__658FEEEAF83694A3");

            entity.HasIndex(e => e.Token, "UQ__RefreshT__1EB4F817BABC0F61").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Token).HasMaxLength(500);

            entity.HasOne(d => d.User).WithMany(p => p.RefreshTokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_RefreshTokens_Users");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1A74271F6C");

            entity.HasIndex(e => e.RoleName, "UQ__Roles__8A2B61601CDF7536").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RoleDescription).HasMaxLength(500).HasColumnName("RoleDescription");
            entity.Property(e => e.RoleName).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.ServiceId).HasName("PK__Services__C51BB00A4185880E");

            entity.ToTable(tb => tb.HasTrigger("tr_Services_UpdateTimestamp"));

            entity.HasIndex(e => e.ServiceSlug, "UQ__Services__3AC75D67EE63C3B2").IsUnique();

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

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C9EB648B2");

            entity.ToTable(tb => tb.HasTrigger("tr_Users_UpdateTimestamp"));

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105349269A55D").IsUnique();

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

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
