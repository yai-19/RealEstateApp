using System;

namespace RealEstateApp.Core.Domain.Exceptions
{
    public class CodigoDuplicadoException : Exception
    {
        public CodigoDuplicadoException()
            : base("El código generado ya existe. Debe generarse uno nuevo.")
        {
        }
    }
}