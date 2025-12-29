using Infrastructure.Percistance.DbModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Percistance.Configurations;

internal class TaskModelConfiguration : IEntityTypeConfiguration<TaskModelDbModel>
{
    public void Configure(EntityTypeBuilder<TaskModelDbModel> builder)
    {
        
    }
}
