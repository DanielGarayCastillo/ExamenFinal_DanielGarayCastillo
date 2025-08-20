using System;
using System.Collections.Generic;
using ProyectoRaiz.Models;
using ProyectoRaiz.Data;

namespace ProyectoRaiz.Services
{
    public class CategoriaService
    {
        private readonly CategoriaRepository _categoriaRepository;

        public CategoriaService()
        {
            _categoriaRepository = new CategoriaRepository();
        }

        public int Create(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nombre))
                throw new ArgumentException("El nombre de la categoría es requerido");

            return _categoriaRepository.Create(categoria);
        }

        public bool Update(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nombre))
                throw new ArgumentException("El nombre de la categoría es requerido");

            return _categoriaRepository.Update(categoria);
        }

        public bool Delete(int id)
        {
            return _categoriaRepository.Delete(id);
        }

        public Categoria GetById(int id)
        {
            return _categoriaRepository.GetById(id);
        }

        public List<Categoria> GetAll()
        {
            return _categoriaRepository.GetAll();
        }

        public List<Categoria> Search(string searchTerm)
        {
            return _categoriaRepository.Search(searchTerm);
        }
    }
}