const state = { page: 1, pageSize: 20 };

const $ = (id) => document.getElementById(id);

function getConfig() {
  return {
    baseUrl: $('apiBaseUrl').value.trim().replace(/\/$/, ''),
    token: $('token').value.trim(),
    campaign: $('campaignCode').value
  };
}

function showStatus(title, message, type = '') {
  const card = document.querySelector('.status-card');
  card.className = `status-card ${type}`;
  $('statusTitle').textContent = title;
  $('statusMessage').textContent = message;
}

async function request(path, options = {}) {
  const { baseUrl, token } = getConfig();
  const response = await fetch(`${baseUrl}${path}`, {
    ...options,
    headers: {
      Authorization: `Bearer ${token}`,
      'Content-Type': 'application/json',
      ...(options.headers || {})
    }
  });

  const data = await response.json().catch(() => ({}));
  if (!response.ok) {
    throw new Error(data.mensaje || `La API respondió ${response.status}.`);
  }
  return data;
}

function formPayload() {
  return {
    tipoDocumento: $('documentType').value,
    numeroDocumento: $('documentNumber').value.trim(),
    nombres: $('firstName').value.trim(),
    apellidos: $('lastName').value.trim(),
    fechaNacimiento: $('birthDate').value,
    celular: $('phone').value.trim(),
    correo: $('email').value.trim(),
    ciudad: $('city').value.trim(),
    canalesAutorizados: [...document.querySelectorAll('input[name="channel"]:checked')].map((input) => input.value),
    aceptaPolitica: $('acceptPolicy').checked,
    versionPolitica: 'PTD-2026-03'
  };
}

async function submitProspect(event) {
  event.preventDefault();
  const form = event.currentTarget;
  if (!form.reportValidity()) return;

  const { campaign } = getConfig();
  try {
    showStatus('Enviando registro', 'Guardando la inscripción en la API...');
    const result = await request(`/api/v1/campaigns/${encodeURIComponent(campaign)}/prospects`, {
      method: 'POST',
      body: JSON.stringify(formPayload())
    });
    const message = result.yaInscrito
      ? 'El prospecto ya estaba inscrito. No se entrega otro obsequio.'
      : result.entregarObsequio ? 'Registro exitoso. Entregar el obsequio.' : 'Registro exitoso. No hay obsequio disponible.';
    showStatus(result.yaInscrito ? 'Registro repetido' : 'Registro completado', message, 'success');
    if (!result.yaInscrito) form.reset();
    await loadProspects();
  } catch (error) {
    showStatus('No fue posible registrar', error.message, 'error');
  }
}

async function loadProspects() {
  const { campaign } = getConfig();
  $('prospectsList').innerHTML = '<p class="empty-state">Cargando registros...</p>';
  try {
    const data = await request(`/api/v1/campaigns/${encodeURIComponent(campaign)}/prospects?page=${state.page}&pageSize=${state.pageSize}`);
    $('prospectsList').innerHTML = data.elementos.length
      ? data.elementos.map((item) => `<article class="prospect"><strong>${escapeHtml(item.nombre)}</strong><small>${escapeHtml(item.documento)} · ${escapeHtml(item.ciudad || '')}</small></article>`).join('')
      : '<p class="empty-state">No hay prospectos para mostrar.</p>';
    $('pageLabel').textContent = `Página ${data.paginacion.pagina}`;
    $('previousButton').disabled = state.page <= 1;
    $('nextButton').disabled = !data.paginacion.haySiguiente;
  } catch (error) {
    $('prospectsList').innerHTML = `<p class="empty-state">${escapeHtml(error.message)}</p>`;
  }
}

function escapeHtml(value) {
  return String(value).replace(/[&<>'"]/g, (character) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', "'": '&#39;', '"': '&quot;' }[character]));
}

$('prospectForm').addEventListener('submit', submitProspect);
$('refreshButton').addEventListener('click', loadProspects);
$('campaignCode').addEventListener('change', () => { state.page = 1; loadProspects(); });
$('previousButton').addEventListener('click', () => { if (state.page > 1) { state.page -= 1; loadProspects(); } });
$('nextButton').addEventListener('click', () => { state.page += 1; loadProspects(); });
loadProspects();
