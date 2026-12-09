import { useEffect } from 'react';
import { useLocation } from 'react-router-dom';
import { getRouteMeta, NOT_FOUND_META } from '../../data/routes';

/**
 * Restores scroll position to top on route change and updates page title/meta tags
 * so direct navigation and browser history transitions feel native.
 */
export function ScrollToTop() {
  const { pathname } = useLocation();

  useEffect(() => {
    window.scrollTo({ top: 0, left: 0, behavior: 'auto' });

    const meta = getRouteMeta(pathname) ?? NOT_FOUND_META;
    document.title = meta.title;

    const descriptionTag = document.querySelector('meta[name="description"]');
    if (descriptionTag) {
      descriptionTag.setAttribute('content', meta.description);
    }

    const ogTitleTag = document.querySelector('meta[property="og:title"]');
    if (ogTitleTag) {
      ogTitleTag.setAttribute('content', meta.title);
    }

    const ogDescTag = document.querySelector('meta[property="og:description"]');
    if (ogDescTag) {
      ogDescTag.setAttribute('content', meta.description);
    }
  }, [pathname]);

  return null;
}
