using eSchoolSystem.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eSchoolSystem.Migrations
{
    [DbContext(typeof(SMSDBContext))]
    [Migration("20261121180000_fix_schedule_exam_class_foreign_key")]
    partial class fix_schedule_exam_class_foreign_key
    {
    }
}
