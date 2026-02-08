using System;
using System.Collections.Generic;
using System.Text;
using Zurich.Challenge.Domain.Common;

namespace Zurich.Challenge.Domain.Entities
{
    public class Insured : Entity
    {
        public string Name { get; private set; }
        public string Cpf { get; private set; }
        public DateTime DateOfBirth { get; private set; }

        private Insured() { }

        public Insured(string name, string cpf, DateTime dateOfBirth)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.");

            if (string.IsNullOrWhiteSpace(cpf))
                throw new ArgumentException("CPF is required.");

            Name = name;
            Cpf = cpf;
            DateOfBirth = dateOfBirth;
        }

        public int GetAge()
        {
            var today = DateTime.UtcNow.Date;
            var age = today.Year - DateOfBirth.Year;

            if (DateOfBirth.Date > today.AddYears(-age))
                age--;

            return age;
        }

        public bool IsAdult()
            => GetAge() >= 18;
    }
}
