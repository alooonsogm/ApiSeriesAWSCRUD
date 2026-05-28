using ApiSeriesAWSCRUD.Data;
using ApiSeriesAWSCRUD.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApiSeriesAWSCRUD.Repositories
{
    public class RepositorySeries
    {
        private SeriesContext context;

        public RepositorySeries( SeriesContext context )
        {
            this.context = context;
        }

        public async Task<List<Serie>> GetSeriesAsync()
        {
            return await this.context.Series.ToListAsync();
        }

        public async Task<Serie> FindSerieAsync( int idSerie )
        {
            return await this.context.Series.FirstOrDefaultAsync(x => x.Id == idSerie);
        }

        private async Task<int> GetMaxIdSerieAsync()
        {
            return await this.context.Series.MaxAsync(x => x.Id) + 1;
        }

        public async Task InsertSerieAsync( string nombre, string imagen, int anyo )
        {
            Serie newSerie = new Serie();
            newSerie.Id = await this.GetMaxIdSerieAsync();
            newSerie.Nombre = nombre;
            newSerie.Imagen = imagen;
            newSerie.Anyo = anyo;
            await this.context.Series.AddAsync(newSerie);
            await this.context.SaveChangesAsync();
        }

        public async Task UpdateSerieAsync( int idSerie, string nombre, string imagen, int anyo )
        {
            Serie serie = await this.FindSerieAsync(idSerie);
            serie.Nombre = nombre;
            serie.Imagen = imagen;
            serie.Anyo = anyo;
            await this.context.SaveChangesAsync();
        }

        public async Task DeleteSerieAsync( int idSerie )
        {
            Serie serie = await this.FindSerieAsync(idSerie);
            this.context.Series.Remove(serie);
            await this.context.SaveChangesAsync();
        }
    }
}
