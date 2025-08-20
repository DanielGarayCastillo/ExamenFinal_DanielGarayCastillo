using System;
using System.Collections.Generic;
using ProyectoRaiz.Models;
using ProyectoRaiz.Data;

namespace ProyectoRaiz.Services
{
    public class PlantaService
    {
        private readonly PlantaRepository _plantaRepository;

        public PlantaService()
        {
            _plantaRepository = new PlantaRepository();
        }

        public int Create(Planta planta)
        {
            if (string.IsNullOrWhiteSpace(planta.Nombre))
                throw new ArgumentException("El nombre de la planta es requerido");

            if (planta.CategoriaId <= 0)
                throw new ArgumentException("Debe seleccionar una categoría");

            if (planta.Precio < 0)
                throw new ArgumentException("El precio no puede ser negativo");

            if (planta.Stock < 0)
                throw new ArgumentException("El stock no puede ser negativo");

            return _plantaRepository.Create(planta);
        }

        public bool Update(Planta planta)
        {
            if (string.IsNullOrWhiteSpace(planta.Nombre))
                throw new ArgumentException("El nombre de la planta es requerido");

            if (planta.CategoriaId <= 0)
                throw new ArgumentException("Debe seleccionar una categoría");

            if (planta.Precio < 0)
                throw new ArgumentException("El precio no puede ser negativo");

            if (planta.Stock < 0)
                throw new ArgumentException("El stock no puede ser negativo");

            return _plantaRepository.Update(planta);
        }

        public bool Delete(int id)
        {
            return _plantaRepository.Delete(id);
        }

        public Planta GetById(int id)
        {
            return _plantaRepository.GetById(id);
        }

        public List<Planta> GetAll()
        {
            return _plantaRepository.GetAll();
        }

        public List<Planta> GetByCategoria(int categoriaId)
        {
            return _plantaRepository.GetByCategoria(categoriaId);
        }

        public List<Planta> Search(string searchTerm)
        {
            return _plantaRepository.Search(searchTerm);
        }
    }
}