import { Outlet, useLocation } from 'react-router-dom';
import { Footer } from './Footer';
import { Navbar } from './Navbar';
import { ScrollToTop } from './ScrollToTop';

export function MainLayout() {
  const { pathname } = useLocation();

  return (
    <div className="flex min-h-screen flex-col bg-asphalt text-ivory selection:bg-chrono-yellow selection:text-asphalt">
      <ScrollToTop />
      <Navbar />
      <main id="contenido-principal" className="flex-1">
        <div key={pathname} className="page-transition">
          <Outlet />
        </div>
      </main>
      <Footer />
    </div>
  );
}
