using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchimbValutar
{
    public interface IMonetizabil
    {
        float ConvertToMoneda(float suma);
        float getValoareActuala(DateTime dateTime, float suma);
    }
}
