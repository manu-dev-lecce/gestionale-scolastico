using ProgettoAPI.Models.Constant;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgettoAPI.Models.Enum
{
    public enum SessoEnum
    {
        [Description(SessoConstant.UOMO)]
        Uomo = 1,
        [Description(SessoConstant.DONNA)]
        Donna = 2,
        [Description(SessoConstant.ALTRO)]
        Altro = 3
    }
}
