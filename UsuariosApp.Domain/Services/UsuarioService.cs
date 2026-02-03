using System;
using System.Collections.Generic;
using System.Text;
using UsuariosApp.Domain.Dtos.Requests;
using UsuariosApp.Domain.Dtos.Responses;
using UsuariosApp.Domain.Interfaces;

namespace UsuariosApp.Domain.Services
{
    public class UsuarioService(IUsuarioRepository usuarioRepository)
    {
        public CriarUsuarioResponse Criar(CriarUsuarioRequest request)
        {
            throw new NotImplementedException();
        }

        public AutenticarUsuarioResponse Autenticar(AutenticarUsuarioRequest request)
        {
            throw new NotImplementedException();
        }
    }
}