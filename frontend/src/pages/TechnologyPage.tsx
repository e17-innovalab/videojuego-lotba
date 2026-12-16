import { PageHeader } from '../components/layout/PageHeader';
import { TechnologySection } from '../components/sections/TechnologySection';

export default function TechnologyPage() {
  return (
    <>
      <PageHeader
        eyebrow="Arquitectura Offline-First y Disciplinas"
        routeMarker="Km 8.0 · Ingeniería Integral"
        title="Cómo viaja cada decisión desde Unity hasta Looker Studio"
        description="Conocé las seis etapas del recorrido del dato anónimo, las garantías de privacidad por diseño y la articulación entre todas las disciplinas del Equipo 17."
        accent="yellow"
      />
      <TechnologySection />
    </>
  );
}
