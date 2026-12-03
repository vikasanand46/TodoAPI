using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using Todo.Infrastructure.Persistance.Entities;

namespace Todo.Infrastructure.Configurations
{
    internal class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(x=>x.Email).HasMaxLength(256).IsRequired();
            builder.Property(x => x.FullName).HasMaxLength(256).IsRequired();
        }
    }

}
