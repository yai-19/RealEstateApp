using System;

namespace RealEstateApp.Core.Domain.Exceptions
{
    public class OfertaYaRespondidaException : Exception
    {
        public OfertaYaRespondidaException()
            : base("Esta oferta ya fue respondida.")
        {
        }
    }
}