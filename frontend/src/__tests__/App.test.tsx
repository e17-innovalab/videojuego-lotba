import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { describe, expect, it, vi } from 'vitest';
import App from '../App';
import { DATA_PIPELINE_STAGES } from '../data/architecture';
import { MANDATORY_CLOSING_LINES, showcaseConfig } from '../data/showcaseConfig';
import { TEAM_MEMBERS } from '../data/team';

// jsdom does not implement window.scrollTo
Object.defineProperty(window, 'scrollTo', { value: vi.fn(), writable: true });

function renderAt(initialRoute: string) {
  return render(
    <MemoryRouter initialEntries={[initialRoute]}>
      <App />
    </MemoryRouter>
  );
}

describe('Frená a Tiempo — Arquitectura Multipágina', () => {
  it('renderiza la portada compacta (/) con Hero, síntesis del propósito, accesos visuales y Footer con logo LOTBA', () => {
    const { container } = renderAt('/');

    expect(screen.getByRole('navigation', { name: /navegación principal/i })).toBeInTheDocument();
    expect(container.querySelector('#inicio')).toBeInTheDocument();
    expect(screen.getByText(/Reserva Ecológica → Humedales · Runner 3D/i)).toBeInTheDocument();
    expect(screen.getByRole('heading', { name: /Conocé Frená a Tiempo/i })).toBeInTheDocument();
    expect(
      screen.getByText(/Una experiencia interactiva que conecta educación, tecnología y prevención/i)
    ).toBeInTheDocument();

    const videoEl = screen.getByLabelText(/Conocé Frená a Tiempo — Video oficial de presentación/i);
    expect(videoEl.tagName).toBe('VIDEO');
    expect(videoEl).toHaveAttribute('src', '/assets/video/frena-a-tiempo-presentacion.mp4');
    expect(videoEl).toHaveAttribute('controls');
    expect(videoEl).not.toHaveAttribute('autoplay');
    expect(container.querySelector('iframe[src*="youtube"]')).not.toBeInTheDocument();
    expect(screen.getByText(/Elegí por dónde empezar/i)).toBeInTheDocument();
    expect(screen.getByText(/Síntesis del Propósito/i)).toBeInTheDocument();

    // Footer includes LOTBA logo
    const lotbaImg = screen.getByAltText(showcaseConfig.challengeSponsor);
    expect(lotbaImg).toHaveAttribute('src', '/assets/branding/lotba-logo.jpg');

    // Home does NOT duplicate full internal pages
    expect(container.querySelector('#gameplay')).not.toBeInTheDocument();
    expect(container.querySelector('#tecnologia')).not.toBeInTheDocument();
  });

  it('renderiza /juego con portada promocional, galería oficial de 6 capturas con Lightbox, recorrido hasta Humedales y FRENAR', async () => {
    renderAt('/juego');

    expect(await screen.findByText(/Humedales: la prueba final\./i)).toBeInTheDocument();
    for (const zone of ['Reserva Ecológica', 'La Boca', 'Obelisco', 'Palermo', 'Humedales']) {
      expect(screen.getAllByText(zone).length).toBeGreaterThan(0);
    }

    // Retro promotional cover clearly identified
    expect(
      screen.getByText(/Arte promocional · Ilustración retro 16-bit \(no representa captura in-game\)/i)
    ).toBeInTheDocument();

    const downloadLink = screen.getByRole('link', { name: /Descargar juego/i });
    expect(downloadLink).toHaveAttribute('href', showcaseConfig.distribution.apkDownloadUrl);
    expect(downloadLink).toHaveAttribute('target', '_blank');
    expect(downloadLink).toHaveAttribute('rel', 'noopener noreferrer');
    expect(screen.getByText(/Disponible para Android · APK/i)).toBeInTheDocument();

    // All 6 captures rendered in exact order
    const expectedTitles = [
      'Comenzá tu recorrido',
      'Explorá Buenos Aires',
      'Elegí tu ritmo',
      'Atravesá la ciudad',
      'Enfrentá nuevos desafíos',
      'Hablar es ganar'
    ];
    for (const title of expectedTitles) {
      expect(screen.getByRole('heading', { name: title })).toBeInTheDocument();
    }

    // Lightbox open and Escape close
    const firstCaptureBtn = screen.getByRole('button', { name: /Ampliar captura: Comenzá tu recorrido/i });
    fireEvent.click(firstCaptureBtn);
    expect(screen.getByRole('dialog')).toBeInTheDocument();
    fireEvent.keyDown(window, { key: 'Escape' });
    expect(screen.queryByRole('dialog')).not.toBeInTheDocument();

    const pinkGemTab = screen.getByRole('tab', { name: /gemas rosas y efecto near-miss/i });
    fireEvent.click(pinkGemTab);
    expect(pinkGemTab).toHaveAttribute('aria-selected', 'true');
    expect(screen.getByText(/representa el efecto «casi ganar»/i)).toBeInTheDocument();

    const brakeButton = screen.getByRole('button', { name: /probar botón frenar/i });
    fireEvent.click(brakeButton);
    expect(screen.getByText(/VELOCIDAD: 0 KM\/H · PAUSA/i)).toBeInTheDocument();
  });

  it('renderiza /proposito con alcance no clínico y las 4 frases obligatorias literales de reflexión', async () => {
    renderAt('/proposito');

    expect(
      await screen.findByText(/disparador pedagógico, no evaluación clínica/i)
    ).toBeInTheDocument();

    for (const line of MANDATORY_CLOSING_LINES) {
      expect(screen.getByText(line)).toBeInTheDocument();
    }
  });

  it('renderiza /analytics directamente con iframe oficial Looker Studio DEMO, aviso obligatorio, Fullscreen y cero QA/DEV', async () => {
    const { container } = renderAt('/analytics');

    expect(await screen.findByRole('heading', { name: /Comprender para prevenir\./i })).toBeInTheDocument();
    expect(
      screen.getByText(/Este dashboard contiene exclusivamente datos ficticios y sintéticos/i)
    ).toBeInTheDocument();

    for (const dim of ['Resumen ejecutivo', 'Comportamiento', 'Decisiones', 'Recuperación']) {
      expect(screen.getByText(dim)).toBeInTheDocument();
    }

    const demoLink = screen.getByRole('link', { name: /^abrir dashboard$/i });
    expect(demoLink).toHaveAttribute('href', showcaseConfig.analyticsDemoExternalUrl);
    expect(showcaseConfig.analyticsDemoExternalUrl).toContain('72c07b8d-1ffe-4d28-8183-345f8f3529e0');

    // Iframe loads directly on entry without prior click
    const iframe = screen.getByTitle('LOTBA | Frená a Tiempo | Analytics DEMO');
    expect(iframe).toBeInTheDocument();
    expect(iframe).toHaveAttribute('src', showcaseConfig.analyticsDemoEmbedUrl);
    expect(iframe).toHaveAttribute('allowfullscreen');

    // Fullscreen API button present
    expect(screen.getByRole('button', { name: /pantalla completa/i })).toBeInTheDocument();

    // Zero QA/DEV/Legacy/credentials
    const fullHtml = container.innerHTML;
    expect(fullHtml).not.toContain('e276afa7');
    expect(fullHtml).not.toContain('onrender.com');
    expect(fullHtml).not.toContain('rjwwjiotjectdclrpjcn');
  });

  it('renderiza /tecnologia con las 6 etapas del dato y /equipo con jerarquía uniforme', async () => {
    const { unmount } = renderAt('/tecnologia');
    await waitFor(() => {
      for (const stage of DATA_PIPELINE_STAGES) {
        expect(screen.getAllByText(stage.title).length).toBeGreaterThan(0);
      }
    });
    unmount();

    renderAt('/equipo');
    await waitFor(() => {
      expect(screen.getByText(/Las personas detrás del desafío/i)).toBeInTheDocument();
      expect(TEAM_MEMBERS).toHaveLength(8);
      for (const member of TEAM_MEMBERS) {
        expect(screen.getByText(member.name)).toBeInTheDocument();
        expect(screen.getByAltText(`Fotografía de ${member.name}`)).toHaveAttribute('src', member.photo);
      }
      expect(screen.queryByRole('link', { name: /María Eugenia Scagliusi/i })).not.toBeInTheDocument();
      expect(screen.getAllByRole('link', { name: /Perfil de LinkedIn de/i })).toHaveLength(7);
      expect(screen.getAllByRole('link', { name: /Perfil de GitHub de/i })).toHaveLength(7);
    });
  });

  it('renderiza página 404 ante rutas inexistentes y permite volver al inicio', async () => {
    renderAt('/ruta-inexistente');

    expect(await screen.findByText(/Esta calle no está en el recorrido/i)).toBeInTheDocument();
    const homeLink = screen.getByRole('link', { name: /volver al inicio/i });
    expect(homeLink).toHaveAttribute('href', '/');
  });
});
