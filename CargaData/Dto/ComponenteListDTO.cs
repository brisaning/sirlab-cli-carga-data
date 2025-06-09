using CargaData.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargaData.Dto
{
    public class ComponenteListDTO : ResponseBase
    {
        public List<ComponenteEntity> Componentes { get; set; }

    }
}
