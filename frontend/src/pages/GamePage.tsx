import { PageHeader } from '../components/layout/PageHeader';
import { GameplaySection } from '../components/sections/GameplaySection';

export default function GamePage() {
  return (
    <>
      <PageHeader
        eyebrow="El Videojuego · Runner 3D Urbano"
        routeMarker="Reserva Ecológica → La Boca → Obelisco → Palermo → Humedales"
        title="Atravesá la ciudad hasta Humedales y decidí cuándo frenar"
        description="Explorá el recorrido completo configurado en Unity, las cinco mecánicas que reflejan sesgos de apuestas digitales, el desafío final en Humedales y el botón FRENAR siempre disponible."
        accent="pink"
      />
      <GameplaySection />
    </>
  );
}
