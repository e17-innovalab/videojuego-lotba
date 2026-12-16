import { PageHeader } from '../components/layout/PageHeader';
import { TeamSection } from '../components/sections/TeamSection';

export default function TeamPage() {
  return (
    <>
      <PageHeader
        eyebrow="Equipo 17 · innova.lab 2da Edición"
        routeMarker="Km 9.5 · Humedales · Creadores"
        title="El equipo multidisciplinario detrás de Frená a Tiempo"
        description="Integrantes y disciplinas que construyeron el videojuego, su narrativa preventiva, la infraestructura de datos y el sitio oficial con igual protagonismo."
        accent="pink"
      />
      <TeamSection />
    </>
  );
}
