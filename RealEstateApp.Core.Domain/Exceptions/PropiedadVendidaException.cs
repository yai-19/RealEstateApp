using System;

namespace RealEstateApp.Core.Domain.Exceptions
{
    public class PropiedadVendidaException : Exception
    {
        public PropiedadVendidaException()
            : base("No se puede modificar una propiedad que ya fue vendida.")
        {
        }

        public PropiedadVendidaException(string mensaje)
            : base(mensaje)
        {
        }
    }
}