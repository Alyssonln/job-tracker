import { Navigate, Route, Routes } from 'react-router'
import { LayoutDoApp } from '@/layout/LayoutDoApp'
import { PaginaCadastrar } from '@/paginas/acesso/PaginaCadastrar'
import { PaginaConfirmarEmail } from '@/paginas/acesso/PaginaConfirmarEmail'
import { PaginaEntrar } from '@/paginas/acesso/PaginaEntrar'
import { PaginaEsqueciMinhaSenha } from '@/paginas/acesso/PaginaEsqueciMinhaSenha'
import { PaginaRedefinirSenha } from '@/paginas/acesso/PaginaRedefinirSenha'
import { PaginaNaoEncontrada } from '@/paginas/PaginaNaoEncontrada'
import {
  PaginaCandidaturas,
  PaginaMeuPerfil,
  PaginaMinhaTrilha,
  PaginaPainel,
  PaginaPoliticaDePrivacidade,
  PaginaRepertorio,
  PaginaTermosDeUso,
} from '@/paginas/SecaoVazia'
import { ROTA_INICIAL } from '@/rotas/retorno'
import { RotaProtegida } from '@/rotas/RotaProtegida'

export function App() {
  return (
    <Routes>
      {/* Públicas */}
      <Route path="entrar" element={<PaginaEntrar />} />
      <Route path="cadastrar" element={<PaginaCadastrar />} />
      <Route path="confirmar-email" element={<PaginaConfirmarEmail />} />
      <Route path="esqueci-minha-senha" element={<PaginaEsqueciMinhaSenha />} />
      <Route path="redefinir-senha" element={<PaginaRedefinirSenha />} />
      <Route path="termos-de-uso" element={<PaginaTermosDeUso />} />
      <Route path="politica-de-privacidade" element={<PaginaPoliticaDePrivacidade />} />

      {/* Internas: exigem sessão */}
      <Route element={<RotaProtegida />}>
        <Route element={<LayoutDoApp />}>
          <Route index element={<Navigate to={ROTA_INICIAL} replace />} />
          <Route path="candidaturas" element={<PaginaCandidaturas />} />
          <Route path="minha-trilha" element={<PaginaMinhaTrilha />} />
          <Route path="repertorio" element={<PaginaRepertorio />} />
          <Route path="painel" element={<PaginaPainel />} />
          <Route path="meu-perfil" element={<PaginaMeuPerfil />} />
        </Route>
      </Route>

      <Route path="*" element={<PaginaNaoEncontrada />} />
    </Routes>
  )
}
