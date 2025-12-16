using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Performance.EN;
using Performance.DAL;

namespace Performance.BL
{
    public class StressService
    {
        private readonly ProductoDAL _ado;
        private readonly ProductoEF _ef;

        public StressService(
            ProductoDAL ado,
            ProductoEF ef)
        {
            _ado = ado;
            _ef = ef;
        }

        public StressResult StressADO(int iteraciones)
        {
            var sw = Stopwatch.StartNew();
            for (int i = 0; i < iteraciones; i++)
                _ado.Listar();
            sw.Stop();

            return new StressResult
            {
                Tecnologia = "ADO.NET + SP",
                Iteraciones = iteraciones,
                TiempoTotalMs = sw.ElapsedMilliseconds
            };
        }

        public StressResult StressEF(int iteraciones)
        {
            var sw = Stopwatch.StartNew();
            for (int i = 0; i < iteraciones; i++)
                _ef.Listar();
            sw.Stop();

            return new StressResult
            {
                Tecnologia = "EF Core",
                Iteraciones = iteraciones,
                TiempoTotalMs = sw.ElapsedMilliseconds
            };
        }
    }

}
