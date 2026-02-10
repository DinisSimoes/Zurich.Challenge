using System;
using System.Collections.Generic;
using System.Text;

namespace Zurich.Challenge.Application.Exceptions
{
    public sealed class InsuredNotFoundException : Exception
    {
        public InsuredNotFoundException(string cpf)
            : base($"Insured with CPF {cpf} was not found.")
        {
        }
    }
}
