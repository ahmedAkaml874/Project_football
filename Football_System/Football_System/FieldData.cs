using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Football_System
{
    internal sealed class FieldInfo
    {
        public string Name { get; }
        public string Location { get; }
        public decimal Price { get; }
        public int Capacity { get; }

        public FieldInfo(string name, string location, decimal price, int capacity)
        {
            Name = name;
            Location = location;
            Price = price;
            Capacity = capacity;
        }

        public override string ToString() => Name;
    }

    internal static class FieldRepository
    {
        public static readonly List<FieldInfo> Fields = new List<FieldInfo>
        {
            new FieldInfo("Green Field 1", "University Street", 200.00m, 1),
            new FieldInfo("Green Field 2", "University Street", 200.00m, 1),
            new FieldInfo("Green Field 3", "Club Street", 190.00m, 1),
            new FieldInfo("Green Field 4", "Club Street", 190.00m, 1),
            new FieldInfo("City Stadium 1", "King Street", 220.00m, 1),
            new FieldInfo("City Stadium 2", "King Street", 220.00m, 1),
            new FieldInfo("Rowad Arena 1", "Industrial Zone", 240.00m, 1),
            new FieldInfo("Rowad Arena 2", "Industrial Zone", 240.00m, 1),
            new FieldInfo("Hilal Pitch 1", "Kamel El-Shenawy", 210.00m, 1),
            new FieldInfo("Hilal Pitch 2", "Kamel El-Shenawy", 210.00m, 1),
            new FieldInfo("Peace Ground 1", "Peace Street", 180.00m, 1),
            new FieldInfo("Peace Ground 2", "Peace Street", 180.00m, 1),
            new FieldInfo("Victory Field 1", "Victory Street", 230.00m, 1),
            new FieldInfo("Victory Field 2", "Victory Street", 230.00m, 1),
            new FieldInfo("Ahram Turf 1", "Ahram District", 170.00m, 1),
            new FieldInfo("Ahram Turf 2", "Ahram District", 170.00m, 1),
            new FieldInfo("Youth Arena 1", "Sports Street", 260.00m, 1),
            new FieldInfo("Youth Arena 2", "Sports Street", 260.00m, 1),
            new FieldInfo("Football Zone 1", "Market Street", 195.00m, 1),
            new FieldInfo("Football Zone 2", "Market Street", 195.00m, 1)
        };

        public static decimal? GetPriceByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            var f = Fields.Find(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
            return f?.Price;
        }

        public static void AddPriceColumn(DataTable dt)
        {
            if (dt == null) return;

            if (!dt.Columns.Contains("Price"))
            {
                dt.Columns.Add(new DataColumn("Price", typeof(decimal)));
            }

            foreach (DataRow row in dt.Rows)
            {
                var fieldName = GetFieldNameFromRow(row);
                var price = GetPriceByName(fieldName) ?? 0m;
                row["Price"] = price;
            }
        }

        // Ensure a canonical "Phone" column exists in the DataTable.
        public static void AddPhoneColumn(DataTable dt)
        {
            if (dt == null) return;

            // If DataTable already has a "Phone" column, nothing to do
            if (dt.Columns.Contains("Phone")) return;

            // Try to find a source column that contains phone data
            var candidateNames = new[] { "Phone", "PhoneNumber", "CustomerPhone", "Tel", "Mobile" };
            string source = null;
            foreach (var c in candidateNames)
            {
                if (dt.Columns.Contains(c))
                {
                    source = c;
                    break;
                }
            }

            // Add canonical column
            dt.Columns.Add(new DataColumn("Phone", typeof(string)));

            if (source != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    r["Phone"] = r[source] == DBNull.Value ? string.Empty : r[source].ToString();
                }
            }
            else
            {
                // leave blank if no source
                foreach (DataRow r in dt.Rows) r["Phone"] = string.Empty;
            }
        }

        public static string GetFieldNameFromRow(DataRow row)
        {
            if (row == null) return string.Empty;

            var candidates = new[] { "FieldName", "Field", "fieldname", "Field_Name", "Name", "FieldNameEN", "FieldTitle" };
            foreach (var c in candidates)
            {
                if (row.Table.Columns.Contains(c) && row[c] != DBNull.Value)
                {
                    return row[c].ToString();
                }
            }

            var fldCol = row.Table.Columns.Cast<DataColumn>()
                .FirstOrDefault(col => col.ColumnName.IndexOf("field", StringComparison.OrdinalIgnoreCase) >= 0);
            if (fldCol != null && row[fldCol] != DBNull.Value) return row[fldCol].ToString();

            return string.Empty;
        }
    }
}