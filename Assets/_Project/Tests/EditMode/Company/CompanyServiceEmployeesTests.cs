using System;
using MonstrInvest.Core;
using NUnit.Framework;

namespace MonstrInvest.Tests
{
    public sealed class CompanyServiceEmployeesTests
    {
        private CompanyService _company;

        [SetUp]
        public void SetUp()
        {
            _company = CompanyService.CreateNew(new GameCalendar(4, 3), 0, 50, 50, 50);
        }

        [Test]
        public void CreateNew_HasNoEmployees()
        {
            Assert.IsEmpty(_company.State.Employees);
        }

        [Test]
        public void AddEmployee_AddsToStateBeforeEvent()
        {
            Employee employee = TestEmployees.Create("emp_0001", "cand_0001");
            Employee received = null;
            int countAtEvent = 0;
            _company.EmployeeAdded += added =>
            {
                received = added;
                countAtEvent = _company.State.Employees.Count;
            };

            _company.AddEmployee(employee);

            Assert.AreSame(employee, received);
            Assert.AreEqual(1, countAtEvent);
            Assert.AreSame(employee, _company.State.Employees[0]);
        }

        [Test]
        public void AddEmployee_WhenIdRepeats_ThrowsAndKeepsState()
        {
            _company.AddEmployee(TestEmployees.Create("emp_0001", "cand_0001"));

            Assert.Throws<InvalidOperationException>(
                () => _company.AddEmployee(TestEmployees.Create("emp_0001", "cand_0002")));
            Assert.AreEqual(1, _company.State.Employees.Count);
        }

        [Test]
        public void AddEmployee_WhenCandidateRepeats_ThrowsAndKeepsState()
        {
            _company.AddEmployee(TestEmployees.Create("emp_0001", "cand_0001"));

            Assert.Throws<InvalidOperationException>(
                () => _company.AddEmployee(TestEmployees.Create("emp_0002", "cand_0001")));
            Assert.AreEqual(1, _company.State.Employees.Count);
        }

        [Test]
        public void AddEmployee_WhenNull_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _company.AddEmployee(null));
        }
    }
}
