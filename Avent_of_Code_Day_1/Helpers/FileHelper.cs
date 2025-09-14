using FileHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advent_of_Code.Helpers
{
    internal class FileHelper
    {
        public TEntity[] GetInputData<TEntity>(string fileName) where TEntity : class
        {
            var inputFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Input", $"{fileName}.txt");
            var engine = new FileHelperEngine<TEntity>();
            var result = engine.ReadFile(inputFilePath);
            return result;
        }

    }
}
