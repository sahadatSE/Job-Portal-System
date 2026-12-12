


﻿using Database.Model;
using Database.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace Database.Context
{
    public class JobPortalContext    : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(
                @"Host=localhost;Port=5432;Database=JPS;Username=postgres;Password=12345;",
                npgsqlOptions => npgsqlOptions.EnableRetryOnFailure());
        }
        public DbSet<User> Users { get; set; }
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<SavedJob> SavedJobs { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<AIJobMatch> AIJobMatches { get; set; }
        public DbSet<AIApplicantEvaluation> AIApplicantEvaluations { get; set; }



        //ViewModels
        public DbSet<ProfileViewModel> ProfileViewModels { get; set; }
        public DbSet<CompanyViewModel> CompanyViewModels { get; set; }
        public DbSet<JobViewModel> JobViewModels { get; set; }  

    }
}
