using System;
using System.Collections.Generic;
using System.Linq;

namespace LeaveManagementSystem
{
    class Program
    {
        static void Main89098080(string[] args)
        {
            Console.WriteLine("=== LEAVE MANAGEMENT SYSTEM ===\n");

            // Seed data
            var employees = SeedEmployees();
            var leaveBalances = SeedLeaveBalances();
            var leaveRequests = new List<LeaveRequest>();

            // Employee applies leave
            ApplyLeave(
                employeeId: 1,
                start: new DateTime(2026, 1, 10),
                end: new DateTime(2026, 1, 12),
                leaveRequests,
                leaveBalances
            );

            // Try overlapping leave (should fail)
            ApplyLeave(
                employeeId: 1,
                start: new DateTime(2026, 1, 11),
                end: new DateTime(2026, 1, 13),
                leaveRequests,
                leaveBalances
            );

            // Manager approves leave
            ApproveLeave(
                leaveRequestId: 1,
                managerId: 2,
                leaveRequests,
                leaveBalances
            );

            // Print final balance
            PrintLeaveBalance(1, leaveBalances);

            Console.WriteLine("\n=== END ===");
        }

        // ================= APPLY LEAVE =================

        static void ApplyLeave(
            int employeeId,
            DateTime start,
            DateTime end,
            List<LeaveRequest> requests,
            List<LeaveBalance> balances)
        {
            Console.WriteLine($"Applying leave: {start:d} → {end:d}");

            if (start > end)
            {
                Console.WriteLine("❌ Invalid date range\n");
                return;
            }

            int totalDays = (end - start).Days + 1;
            var balance = balances.First(b => b.EmployeeId == employeeId);

            if (balance.AvailableDays < totalDays)
            {
                Console.WriteLine("❌ Insufficient leave balance\n");
                return;
            }

            // CORRECT overlap check
            //n 1 5 
            //e    10 15            
            //e 1 5 
            //n    10 15
            bool overlap = requests.Any(r =>
                r.EmployeeId == employeeId &&
                r.Status != LeaveStatus.Rejected &&
                !(end < r.StartDate || start > r.EndDate)
            );

            if (overlap)
            {
                Console.WriteLine("❌ Overlapping leave exists\n");
                return;
            }

            var request = new LeaveRequest
            {
                LeaveRequestId = requests.Count + 1,
                EmployeeId = employeeId,
                ManagerId = 2,
                StartDate = start,
                EndDate = end,
                TotalDays = totalDays,
                Status = LeaveStatus.Pending
            };

            requests.Add(request);
            Console.WriteLine($"✅ Leave applied successfully (RequestId: {request.LeaveRequestId})\n");
        }

        // ================= APPROVE LEAVE =================

        static void ApproveLeave(
            int leaveRequestId,
            int managerId,
            List<LeaveRequest> requests,
            List<LeaveBalance> balances)
        {
            Console.WriteLine($"Approving Leave Request: {leaveRequestId}");

            var request = requests.FirstOrDefault(r => r.LeaveRequestId == leaveRequestId);

            if (request == null || request.Status != LeaveStatus.Pending)
            {
                Console.WriteLine("❌ Invalid or already processed request\n");
                return;
            }

            if (request.ManagerId != managerId)
            {
                Console.WriteLine("❌ Unauthorized approval\n");
                return;
            }

            var balance = balances.First(b => b.EmployeeId == request.EmployeeId);

            balance.AvailableDays -= request.TotalDays;
            balance.UsedDays += request.TotalDays;

            request.Status = LeaveStatus.Approved;
            request.ApprovedOn = DateTime.Now;

            Console.WriteLine("✅ Leave approved successfully\n");
        }

        // ================= PRINT BALANCE =================

        static void PrintLeaveBalance(int employeeId, List<LeaveBalance> balances)
        {
            var balance = balances.First(b => b.EmployeeId == employeeId);

            Console.WriteLine("📊 FINAL LEAVE BALANCE");
            Console.WriteLine($"Employee ID : {employeeId}");
            Console.WriteLine($"Available  : {balance.AvailableDays}");
            Console.WriteLine($"Used       : {balance.UsedDays}");
        }

        // ================= SEED DATA =================

        static List<Employee> SeedEmployees()
        {
            return new List<Employee>
            {
                new Employee { EmployeeId = 1, Name = "Raghav", Role = Role.Employee, ManagerId = 2 },
                new Employee { EmployeeId = 2, Name = "Manager", Role = Role.Manager }
            };
        }

        static List<LeaveBalance> SeedLeaveBalances()
        {
            return new List<LeaveBalance>
            {
                new LeaveBalance
                {
                    EmployeeId = 1,
                    AvailableDays = 10,
                    UsedDays = 0
                }
            };
        }
    }

    // ================= ENTITIES =================

    class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public Role Role { get; set; }
        public int? ManagerId { get; set; }
    }

    class LeaveRequest
    {
        public int LeaveRequestId { get; set; }
        public int EmployeeId { get; set; }
        public int ManagerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public LeaveStatus Status { get; set; }
        public DateTime? ApprovedOn { get; set; }
    }

    class LeaveBalance
    {
        public int EmployeeId { get; set; }
        public int AvailableDays { get; set; }
        public int UsedDays { get; set; }
    }

    // ================= ENUMS =================

    enum Role
    {
        Employee,
        Manager,
        HR
    }

    enum LeaveStatus
    {
        Pending,
        Approved,
        Rejected
    }
}
