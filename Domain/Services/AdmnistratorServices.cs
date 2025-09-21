using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MinimalAPI.Domain.DTOs;
using MinimalAPI.Domain.Entities;
using MinimalAPI.Domain.Interfaces;
using MinimalAPI.Domain.ModelViews;
using MinimalAPI.Infrastructure.DataBases;

namespace MinimalAPI.Domain.Services
{
    public class AdmnistratorServices : IAdmnistratorServices
    {

        private readonly Context context;

        public AdmnistratorServices(Context _context)
        {
            context = _context;
        }

        public Administrator? Login(LoginDTO loginDTO)
        {
            var administrator = context.Administrators.FirstOrDefault(element => element.Email == loginDTO.Email && element.Senha == loginDTO.Senha);
            return administrator;
        }

        public void Create(Administrator administrator)
        {
            context.Administrators.Add(administrator);
            context.SaveChanges();
        }

        public void Delete(Administrator administrator)
        {
            context.Administrators.Remove(administrator);
            context.SaveChanges();
        }

        public void UpdateAdmnistrator(int id, Administrator administrator)
        {
            var updateAdmnistrator = context.Administrators.Find(id);

            if (updateAdmnistrator == null)
            {
                System.Console.WriteLine("Admnistrator not Found!");
            }

            updateAdmnistrator.Email = administrator.Email;
            updateAdmnistrator.Senha = administrator.Senha;
            updateAdmnistrator.Perfil = administrator.Perfil;

            context.SaveChanges();
        }

        public AdmnistratorModelView GetById(int id)
        {
            var administrator = context.Administrators.Find(id);

            var output = new AdmnistratorModelView
            {
                Id = administrator.Id,
                Email = administrator.Email,
                Perfil = administrator.Perfil
            };

            return output;
        }

        public List<AdmnistratorModelView> GetAllAdmnistrators(int pagina = 1)
        {

            int itemsPerPage = 10;

            var query = context.Administrators.Select(admnistrator => new AdmnistratorModelView
            {
                Id = admnistrator.Id,
                Email = admnistrator.Email,
                Perfil = admnistrator.Perfil
            }).Skip((pagina - 1) * itemsPerPage).Take(itemsPerPage);

            // Pula os itens das páginas anteriores e pega só os da página pedida
            query = query.Skip(((int)pagina - 1) * itemsPerPage).Take(itemsPerPage);
            
            // Executa a query no banco e retorna como lista
            return query.ToList();

        }

        public Administrator GetByIdForDelete(int id)
        {
            var administrator = context.Administrators.Find(id);

            return administrator;
        }
    }
}