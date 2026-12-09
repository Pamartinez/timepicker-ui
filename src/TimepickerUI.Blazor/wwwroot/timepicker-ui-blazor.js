const RIPPLE_CLASS = 'is-rippling';
const HOLD_CLASS = 'ripple-hold';

let scrollLocked = false;
let savedPaddingRight = '';
let savedOverflow = '';

export function lockScroll() {
  if (scrollLocked) return;
  const body = document.body;
  const scrollbarWidth = window.innerWidth - document.documentElement.clientWidth;
  savedPaddingRight = body.style.paddingRight;
  savedOverflow = body.style.overflow;
  if (scrollbarWidth > 0) {
    const current = parseFloat(getComputedStyle(body).paddingRight) || 0;
    body.style.paddingRight = `${current + scrollbarWidth}px`;
  }
  body.style.overflow = 'hidden';
  scrollLocked = true;
}

export function unlockScroll() {
  if (!scrollLocked) return;
  document.body.style.overflow = savedOverflow;
  document.body.style.paddingRight = savedPaddingRight;
  scrollLocked = false;
}

export function prefersReducedMotion() {
  return window.matchMedia('(prefers-reduced-motion: reduce)').matches;
}

export async function nextFrames(count) {
  const frames = count || 1;
  for (let i = 0; i < frames; i++) {
    await new Promise((resolve) => requestAnimationFrame(resolve));
  }
}

export function focusElement(el) {
  if (el && typeof el.focus === 'function') {
    try {
      el.focus();
    } catch {
      /* ignore */
    }
  }
}

export function capturePointer(el, pointerId) {
  if (el && typeof el.setPointerCapture === 'function') {
    try {
      el.setPointerCapture(pointerId);
    } catch {
      /* ignore */
    }
  }
}

export function releasePointer(el, pointerId) {
  if (el && typeof el.releasePointerCapture === 'function') {
    try {
      el.releasePointerCapture(pointerId);
    } catch {
      /* ignore */
    }
  }
}

function startRipple(e) {
  const target = e.target;
  const el = target.hasAttribute && target.hasAttribute('data-md3-ripple')
    ? target
    : target.closest && target.closest('[data-md3-ripple]');
  if (!el) return;
  if (e.button !== 0 && e.pointerType === 'mouse') return;

  const rect = el.getBoundingClientRect();
  const size = Math.max(rect.width, rect.height) * 2;
  el.style.setProperty('--ripple-size', `${size}px`);
  el.style.setProperty('--ripple-x', `${e.clientX - rect.left}px`);
  el.style.setProperty('--ripple-y', `${e.clientY - rect.top}px`);

  el.classList.remove(RIPPLE_CLASS, HOLD_CLASS);
  void el.offsetWidth;
  el.classList.add(RIPPLE_CLASS, HOLD_CLASS);
  el._rippleHold = true;
}

function endRipple(e) {
  const target = e.target;
  const el = target.hasAttribute && target.hasAttribute('data-md3-ripple')
    ? target
    : target.closest && target.closest('[data-md3-ripple]');
  if (!el || !el._rippleHold) return;
  el._rippleHold = false;
  el.classList.remove(HOLD_CLASS);
  setTimeout(() => el.classList.remove(RIPPLE_CLASS), 1000);
}

export function initRipple(root) {
  if (!root) return;
  root.addEventListener('pointerdown', startRipple);
  root.addEventListener('pointerup', endRipple);
  root.addEventListener('pointercancel', endRipple);
}
