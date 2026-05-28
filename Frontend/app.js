(function bootstrapDashboard() {
  const App = window.AirbnbApp;
  const FALLBACK_IMAGES = [
    "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=1200&q=80",
    "https://images.unsplash.com/photo-1484154218962-a197022b5858?auto=format&fit=crop&w=1200&q=80",
    "https://images.unsplash.com/photo-1494526585095-c41746248156?auto=format&fit=crop&w=1200&q=80"
  ];
  const GUEST_NAMES = ["Amelia", "Jonas", "Lea", "Ethan", "Sara", "Mila", "Noah", "Elira"];
  const MESSAGE_TOPICS = [
    "asked about check-in timing",
    "requested parking details",
    "wants Wi-Fi instructions",
    "confirmed a late arrival",
    "asked for local recommendations"
  ];

  const state = {
    listings: [],
    addFiles: [],
    updateFiles: [],
    modalListing: null,
    modalIndex: 0,
    snapshot: createEmptySnapshot()
  };

  const refs = {
    pages: Array.from(document.querySelectorAll(".page")),
    navLinks: Array.from(document.querySelectorAll(".nav-link")),
    userBadge: document.getElementById("user-badge"),
    profileName: document.getElementById("profile-name"),
    profileAvatar: document.getElementById("profile-avatar"),
    listingGrid: document.getElementById("listing-grid"),
    listingGridSkeleton: document.getElementById("listing-grid-skeleton"),
    emptyState: document.getElementById("empty-state"),
    listingCountPill: document.getElementById("listing-count-pill"),
    filterForm: document.getElementById("filter-form"),
    clearFiltersBtn: document.getElementById("clear-filters"),
    refreshBtn: document.getElementById("refresh-btn"),
    workspaceSearchForm: document.getElementById("workspace-search-form"),
    workspaceSearchInput: document.getElementById("workspace-search-input"),
    dashboardAddListing: document.getElementById("dashboard-add-listing"),
    sidebarAddListing: document.getElementById("sidebar-add-listing"),
    dashboardOpenEditor: document.getElementById("dashboard-open-editor"),
    settingsOpenEditor: document.getElementById("settings-open-editor"),
    notificationsBtn: document.getElementById("notifications-btn"),
    workspaceLastSync: document.getElementById("workspace-last-sync"),
    workspaceHeaderNote: document.getElementById("workspace-header-note"),
    notificationCount: document.getElementById("notification-count"),
    statTotal: document.getElementById("stat-total"),
    statBookings: document.getElementById("stat-bookings"),
    statRevenue: document.getElementById("stat-revenue"),
    statOccupancy: document.getElementById("stat-occupancy"),
    chartRevenueTotal: document.getElementById("chart-revenue-total"),
    chartOccupancyCopy: document.getElementById("chart-occupancy-copy"),
    chartBookingCopy: document.getElementById("chart-booking-copy"),
    bookingTrendValue: document.getElementById("booking-trend-value"),
    bookingTrendCopy: document.getElementById("booking-trend-copy"),
    occupancyProgressText: document.getElementById("occupancy-progress-text"),
    occupancyProgressBar: document.getElementById("occupancy-progress-bar"),
    analyticsInsightPill: document.getElementById("analytics-insight-pill"),
    propertyPreviewNote: document.getElementById("property-preview-note"),
    propertyPreviewList: document.getElementById("property-preview-list"),
    revenueBars: document.getElementById("revenue-bars"),
    recentActivityList: document.getElementById("recent-activity-list"),
    messageFeed: document.getElementById("message-feed"),
    activityCountPill: document.getElementById("activity-count-pill"),
    messageCountPill: document.getElementById("message-count-pill"),
    sidebarCheckins: document.getElementById("sidebar-checkins"),
    sidebarMessages: document.getElementById("sidebar-messages"),
    reservationTableBody: document.getElementById("reservation-table-body"),
    reservationSummaryPill: document.getElementById("reservation-summary-pill"),
    addForm: document.getElementById("add-form"),
    updateForm: document.getElementById("update-form"),
    addImagesInput: document.getElementById("add-images"),
    updateImagesInput: document.getElementById("update-images"),
    addDropzone: document.getElementById("add-dropzone"),
    updateDropzone: document.getElementById("update-dropzone"),
    addPreviewList: document.getElementById("add-preview-list"),
    updatePreviewList: document.getElementById("update-preview-list"),
    updateExistingImages: document.getElementById("update-existing-images"),
    addUploadSummary: document.getElementById("add-upload-summary"),
    updateUploadSummary: document.getElementById("update-upload-summary"),
    themeToggle: document.getElementById("theme-toggle"),
    modal: document.getElementById("listing-modal"),
    modalCloseBtn: document.getElementById("modal-close-btn"),
    modalStage: document.getElementById("modal-image-stage"),
    modalThumbnails: document.getElementById("modal-thumbnails"),
    modalTitle: document.getElementById("modal-title"),
    modalLocation: document.getElementById("modal-location"),
    modalPrice: document.getElementById("modal-price"),
    modalDescription: document.getElementById("modal-description"),
    modalOwner: document.getElementById("modal-owner"),
    modalCreated: document.getElementById("modal-created"),
    modalUpdated: document.getElementById("modal-updated"),
    modalPrevBtn: document.getElementById("modal-prev-btn"),
    modalNextBtn: document.getElementById("modal-next-btn"),
    modalEditBtn: document.getElementById("modal-edit-btn")
  };

  function createEmptySnapshot() {
    return {
      totalListings: 0,
      activeBookings: 0,
      monthlyRevenue: 0,
      occupancyRate: 0,
      bookingTrend: 0,
      revenueSeries: [],
      reservations: [],
      activityFeed: [],
      messageFeed: [],
      propertyPreviews: [],
      todayCheckins: 0,
      unreadMessages: 0
    };
  }

  function getSession() {
    return App.getSession();
  }

  function getCurrentUserId() {
    return Number(getSession()?.id || 0);
  }

  function clamp(value, min, max) {
    return Math.min(Math.max(value, min), max);
  }

  function escapeHtml(value) {
    return String(value ?? "")
      .replaceAll("&", "&amp;")
      .replaceAll("<", "&lt;")
      .replaceAll(">", "&gt;")
      .replaceAll('"', "&quot;")
      .replaceAll("'", "&#39;");
  }

  function formatCompactCurrency(value) {
    return new Intl.NumberFormat("en-US", {
      style: "currency",
      currency: "USD",
      maximumFractionDigits: 0
    }).format(Number(value) || 0);
  }

  function formatShortDate(value) {
    if (!value) {
      return "TBD";
    }

    const date = new Date(value);
    if (Number.isNaN(date.getTime())) {
      return "TBD";
    }

    return new Intl.DateTimeFormat("en-US", {
      month: "short",
      day: "numeric"
    }).format(date);
  }

  function formatFullDate(value) {
    if (!value) {
      return "Not available";
    }

    const date = new Date(value);
    if (Number.isNaN(date.getTime())) {
      return "Not available";
    }

    return new Intl.DateTimeFormat("en-US", {
      month: "short",
      day: "numeric",
      year: "numeric"
    }).format(date);
  }

  function formatRelativeTime(value) {
    if (!value) {
      return "Just now";
    }

    const date = new Date(value);
    if (Number.isNaN(date.getTime())) {
      return "Just now";
    }

    const diffMs = Date.now() - date.getTime();
    const diffHours = Math.max(0, Math.round(diffMs / (1000 * 60 * 60)));

    if (diffHours < 1) {
      return "Just now";
    }

    if (diffHours < 24) {
      return `${diffHours}h ago`;
    }

    const diffDays = Math.round(diffHours / 24);
    return `${diffDays}d ago`;
  }

  function getFallbackImage(listing) {
    const source = String(listing?.title || listing?.city || "listing");
    const index = source.length % FALLBACK_IMAGES.length;
    return FALLBACK_IMAGES[index];
  }

  function getListingMedia(listing) {
    if (listing.images.length > 0) {
      return listing.images.map((image) => image.url);
    }

    if (listing.coverImageUrl) {
      return [listing.coverImageUrl];
    }

    return [getFallbackImage(listing)];
  }

  function getListingDescription(listing) {
    const normalized = listing.description.trim();
    if (normalized) {
      return normalized;
    }

    const cityText = listing.city ? ` in ${listing.city}` : "";
    return `Comfortable stay${cityText} managed from your host workspace.`;
  }

  function normalizeListing(rawItem) {
    const images = Array.isArray(rawItem.images)
      ? rawItem.images.map((image) => ({
          id: image.id ?? image.Id,
          url: App.resolveAssetUrl(image.url ?? image.Url),
          contentType: image.contentType ?? image.ContentType ?? "",
          sizeInBytes: image.sizeInBytes ?? image.SizeInBytes ?? 0,
          sortOrder: image.sortOrder ?? image.SortOrder ?? 0
        }))
      : [];

    return {
      id: rawItem.id ?? rawItem.Id,
      title: rawItem.title ?? rawItem.Title ?? "",
      price: Number(rawItem.price ?? rawItem.Price ?? 0),
      ownerId: Number(rawItem.ownerId ?? rawItem.OwnerId ?? 0),
      city: rawItem.city ?? rawItem.City ?? "",
      description: rawItem.description ?? rawItem.Description ?? "",
      createdAtUtc: rawItem.createdAtUtc ?? rawItem.CreatedAtUtc ?? "",
      updatedAtUtc: rawItem.updatedAtUtc ?? rawItem.UpdatedAtUtc ?? "",
      imageCount: rawItem.imageCount ?? rawItem.ImageCount ?? images.length,
      coverImageUrl: App.resolveAssetUrl(rawItem.coverImageUrl ?? rawItem.CoverImageUrl ?? ""),
      images
    };
  }

  function getListingRating(listing, index) {
    const value = 4.6 + (((listing.id || index) + listing.images.length) % 4) * 0.1;
    return value.toFixed(1);
  }

  function getListingOccupancy(listing, index) {
    return clamp(64 + ((index * 7 + listing.images.length * 4 + Math.round(listing.price) % 11) % 24), 58, 94);
  }

  function getListingMonthlyRevenue(listing, index) {
    return Math.round(listing.price * (7 + (index % 4)));
  }

  function buildQueryString() {
    const params = new URLSearchParams();
    const title = document.getElementById("filter-title").value.trim();
    const city = document.getElementById("filter-city").value.trim();
    const minPrice = document.getElementById("filter-min-price").value;
    const maxPrice = document.getElementById("filter-max-price").value;
    const sortBy = document.getElementById("sort-by").value;
    const order = document.getElementById("sort-order").value;

    if (title) {
      params.set("title", title);
    }

    if (city) {
      params.set("city", city);
    }

    if (minPrice) {
      params.set("minPrice", minPrice);
    }

    if (maxPrice) {
      params.set("maxPrice", maxPrice);
    }

    if (sortBy) {
      params.set("sortBy", sortBy);
    }

    if (order) {
      params.set("order", order);
    }

    const query = params.toString();
    return query ? `?${query}` : "";
  }

  function showPage(targetId) {
    refs.pages.forEach((page) => {
      page.classList.toggle("active", page.id === targetId);
    });
  }

  function activateNav(navKey) {
    refs.navLinks.forEach((link) => {
      link.classList.toggle("active", link.dataset.navKey === navKey);
    });
  }

  function showDashboardSection(sectionId, navKey) {
    showPage("dashboard-page");
    activateNav(navKey);
    const section = document.getElementById(sectionId);
    if (section) {
      requestAnimationFrame(() => {
        section.scrollIntoView({ behavior: "smooth", block: "start" });
      });
    }
  }

  function hydrateProfile() {
    const session = getSession();
    const username = session?.username || "host";
    const initial = username.charAt(0).toUpperCase() || "H";

    refs.userBadge.textContent = username;
    refs.profileName.textContent = username;
    refs.profileAvatar.textContent = initial;
  }

  function setWorkspaceSyncLabel() {
    refs.workspaceLastSync.textContent = `Last sync ${new Date().toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })}`;
  }

  function renderSkeletons(count = 6) {
    refs.listingGridSkeleton.innerHTML = "";
    for (let index = 0; index < count; index += 1) {
      const placeholder = document.createElement("div");
      placeholder.className = "skeleton-card";
      refs.listingGridSkeleton.appendChild(placeholder);
    }
  }

  function clearSkeletons() {
    refs.listingGridSkeleton.innerHTML = "";
  }

  function addDays(date, days) {
    const next = new Date(date);
    next.setDate(next.getDate() + days);
    return next;
  }

  function getRecentMonths(count = 6) {
    const labels = [];
    const base = new Date();

    for (let index = count - 1; index >= 0; index -= 1) {
      const month = new Date(base.getFullYear(), base.getMonth() - index, 1);
      labels.push(month.toLocaleDateString("en-US", { month: "short" }));
    }

    return labels;
  }

  function buildRevenueSeries(listings) {
    const monthLabels = getRecentMonths();
    const totalRate = listings.reduce((sum, listing) => sum + listing.price, 0);
    const averageRate = listings.length ? totalRate / listings.length : 0;
    const baseFactor = listings.length ? averageRate * Math.max(1, listings.length) : 0;

    return monthLabels.map((label, index) => {
      const factor = 0.74 + index * 0.09;
      const value = Math.round(baseFactor * factor * 4.1);
      return { label, value };
    });
  }

  function buildReservations(listings) {
    const sorted = [...listings].sort((left, right) => {
      const leftDate = new Date(left.updatedAtUtc || left.createdAtUtc || 0).getTime();
      const rightDate = new Date(right.updatedAtUtc || right.createdAtUtc || 0).getTime();
      return rightDate - leftDate;
    });

    return sorted.slice(0, 5).map((listing, index) => {
      const nights = 2 + (index % 4);
      const checkInDate = addDays(new Date(), index + 1);
      const statusClass = index === 0 ? "today" : index === 2 ? "pending" : "confirmed";
      const statusLabel = statusClass === "today" ? "Today" : statusClass === "pending" ? "Pending" : "Confirmed";

      return {
        guest: GUEST_NAMES[(listing.id + index) % GUEST_NAMES.length],
        property: listing.title,
        date: checkInDate,
        nights,
        statusClass,
        statusLabel,
        amount: Math.round(listing.price * nights),
        location: listing.city || "Flexible stay"
      };
    });
  }

  function buildActivityFeed(listings, reservations) {
    const updates = listings.slice(0, 4).map((listing, index) => ({
      icon: index % 2 === 0 ? "P" : "L",
      title: index % 2 === 0 ? "Listing updated" : "Pricing reviewed",
      description: `${listing.title} ${index % 2 === 0 ? "was refreshed with cleaner content." : "was checked against current demand."}`,
      time: formatRelativeTime(listing.updatedAtUtc || listing.createdAtUtc)
    }));

    const bookingItems = reservations.slice(0, 2).map((reservation, index) => ({
      icon: index === 0 ? "B" : "M",
      title: index === 0 ? "New booking received" : "Guest message received",
      description: index === 0
        ? `${reservation.guest} confirmed ${reservation.property} for ${reservation.nights} nights.`
        : `${reservation.guest} ${MESSAGE_TOPICS[index % MESSAGE_TOPICS.length]} for ${reservation.property}.`,
      time: index === 0 ? "10m ago" : "34m ago"
    }));

    return [...bookingItems, ...updates].slice(0, 4);
  }

  function buildMessageFeed(reservations) {
    return reservations.slice(0, 2).map((reservation, index) => ({
      guest: reservation.guest,
      title: index === 0 ? "Guest message received" : "Reservation follow-up",
      preview: `${reservation.guest} ${MESSAGE_TOPICS[index % MESSAGE_TOPICS.length]} for ${reservation.property}.`,
      unread: index < 2,
      time: index === 0 ? "8m ago" : index === 1 ? "1h ago" : "3h ago"
    }));
  }

  function buildPropertyPreviews(listings) {
    return [...listings]
      .sort((left, right) => right.price - left.price)
      .slice(0, 3)
      .map((listing, index) => ({
        id: listing.id,
        title: listing.title,
        city: listing.city || "Location pending",
        image: getListingMedia(listing)[0],
        occupancy: getListingOccupancy(listing, index),
        revenue: getListingMonthlyRevenue(listing, index),
        price: listing.price
      }));
  }

  function buildSnapshot(listings) {
    const revenueSeries = buildRevenueSeries(listings);
    const reservations = buildReservations(listings);
    const propertyPreviews = buildPropertyPreviews(listings);
    const activityFeed = buildActivityFeed(listings, reservations);
    const messageFeed = buildMessageFeed(reservations);
    const totalListings = listings.length;
    const activeBookings = reservations.length;
    const monthlyRevenue = revenueSeries.length ? revenueSeries[revenueSeries.length - 1].value : 0;
    const occupancyRate = totalListings ? clamp(58 + activeBookings * 5 + Math.max(0, totalListings - 2), 56, 94) : 0;
    const previousRevenue = revenueSeries.length > 1 ? revenueSeries[revenueSeries.length - 2].value : 0;
    const bookingTrend = previousRevenue > 0 ? Math.round(((monthlyRevenue - previousRevenue) / previousRevenue) * 100) : 0;
    const todayCheckins = reservations.filter((reservation) => reservation.statusClass === "today").length;
    const unreadMessages = messageFeed.filter((message) => message.unread).length;

    return {
      totalListings,
      activeBookings,
      monthlyRevenue,
      occupancyRate,
      bookingTrend,
      revenueSeries,
      reservations,
      activityFeed,
      messageFeed,
      propertyPreviews,
      todayCheckins,
      unreadMessages
    };
  }

  function renderStats(snapshot) {
    refs.workspaceHeaderNote.textContent = snapshot.totalListings
      ? `${snapshot.totalListings} live listing${snapshot.totalListings === 1 ? "" : "s"}, ${snapshot.activeBookings} active booking${snapshot.activeBookings === 1 ? "" : "s"}, and ${formatCompactCurrency(snapshot.monthlyRevenue)} projected this month.`
      : "Track bookings, pricing and guest activity across your active properties.";
    refs.statTotal.textContent = String(snapshot.totalListings);
    refs.statBookings.textContent = String(snapshot.activeBookings);
    refs.statRevenue.textContent = formatCompactCurrency(snapshot.monthlyRevenue);
    refs.statOccupancy.textContent = `${snapshot.occupancyRate}%`;
    refs.listingCountPill.textContent = `${snapshot.totalListings} listing${snapshot.totalListings === 1 ? "" : "s"}`;
    refs.chartRevenueTotal.textContent = formatCompactCurrency(snapshot.monthlyRevenue);
    refs.chartOccupancyCopy.textContent = `${snapshot.occupancyRate}% occupancy`;
    refs.chartBookingCopy.textContent = `${snapshot.activeBookings} active bookings`;
    refs.bookingTrendValue.textContent = `${snapshot.bookingTrend >= 0 ? "+" : ""}${snapshot.bookingTrend}%`;
    refs.bookingTrendCopy.textContent = snapshot.bookingTrend >= 0
      ? "Compared with the previous month"
      : "Short dip versus the previous month";
    refs.occupancyProgressText.textContent = `${snapshot.occupancyRate}%`;
    refs.occupancyProgressBar.style.width = `${snapshot.occupancyRate}%`;
    refs.analyticsInsightPill.textContent = snapshot.bookingTrend >= 0
      ? `${snapshot.bookingTrend >= 0 ? "+" : ""}${snapshot.bookingTrend}% vs last month`
      : `${snapshot.bookingTrend}% vs last month`;
    refs.propertyPreviewNote.textContent = snapshot.propertyPreviews.length
      ? "Highest earning stays"
      : "No properties yet";
    refs.activityCountPill.textContent = `${snapshot.activityFeed.length} updates`;
    refs.messageCountPill.textContent = `${snapshot.unreadMessages} unread`;
    refs.reservationSummaryPill.textContent = `${snapshot.activeBookings} scheduled stay${snapshot.activeBookings === 1 ? "" : "s"}`;
    refs.sidebarCheckins.textContent = String(snapshot.todayCheckins);
    refs.sidebarMessages.textContent = String(snapshot.unreadMessages);
    refs.notificationCount.textContent = String(snapshot.unreadMessages + snapshot.todayCheckins);
    setWorkspaceSyncLabel();
  }

  function renderRevenueBars(snapshot) {
    refs.revenueBars.innerHTML = "";

    if (!snapshot.revenueSeries.length) {
      refs.revenueBars.innerHTML = `
        <div class="empty-state">
          <h4>No revenue data yet</h4>
          <p>Create a listing to start filling the performance chart.</p>
        </div>
      `;
      return;
    }

    const maxValue = Math.max(...snapshot.revenueSeries.map((item) => item.value), 1);

    snapshot.revenueSeries.forEach((item) => {
      const article = document.createElement("article");
      article.className = "revenue-bar";
      article.innerHTML = `
        <div class="revenue-bar-track">
          <span class="revenue-bar-fill" style="height: ${Math.max(16, Math.round((item.value / maxValue) * 100))}%"></span>
        </div>
        <strong>${formatCompactCurrency(item.value)}</strong>
        <span>${item.label}</span>
      `;
      refs.revenueBars.appendChild(article);
    });
  }

  function renderPropertyPreviews(snapshot) {
    refs.propertyPreviewList.innerHTML = "";

    if (!snapshot.propertyPreviews.length) {
      refs.propertyPreviewList.innerHTML = `
        <div class="empty-state">
          <h4>No highlighted properties</h4>
          <p>Property previews will appear here once listings are available.</p>
        </div>
      `;
      return;
    }

    snapshot.propertyPreviews.forEach((item) => {
      const card = document.createElement("article");
      card.className = "property-preview-card";
      card.innerHTML = `
        <img src="${escapeHtml(item.image)}" alt="${escapeHtml(item.title)}" />
        <div class="property-preview-main">
          <strong>${escapeHtml(item.title)}</strong>
          <span>${escapeHtml(item.city)}</span>
          <span>${item.occupancy}% occupancy</span>
        </div>
        <div class="property-preview-meta">
          <strong>${formatCompactCurrency(item.revenue)}</strong>
          <span>${formatCompactCurrency(item.price)} nightly</span>
        </div>
      `;
      refs.propertyPreviewList.appendChild(card);
    });
  }

  function renderActivityFeed(snapshot) {
    refs.recentActivityList.innerHTML = "";

    if (!snapshot.activityFeed.length) {
      refs.recentActivityList.innerHTML = `
        <div class="empty-state">
          <h4>No activity yet</h4>
          <p>Your latest updates and booking events will show up here.</p>
        </div>
      `;
      return;
    }

    snapshot.activityFeed.forEach((item) => {
      const article = document.createElement("article");
      article.className = "activity-item";
      article.innerHTML = `
        <span class="activity-icon">${escapeHtml(item.icon)}</span>
        <div class="activity-copy">
          <strong>${escapeHtml(item.title)}</strong>
          <p>${escapeHtml(item.description)}</p>
        </div>
        <span class="activity-time">${escapeHtml(item.time)}</span>
      `;
      refs.recentActivityList.appendChild(article);
    });
  }

  function renderMessageFeed(snapshot) {
    refs.messageFeed.innerHTML = "";

    if (!snapshot.messageFeed.length) {
      refs.messageFeed.innerHTML = `
        <div class="empty-state">
          <h4>No guest messages yet</h4>
          <p>Guest replies and booking follow-ups will appear here.</p>
        </div>
      `;
      return;
    }

    snapshot.messageFeed.forEach((item) => {
      const article = document.createElement("article");
      article.className = `message-item ${item.unread ? "unread" : ""}`;
      article.innerHTML = `
        <span class="message-icon">${escapeHtml(item.guest.charAt(0).toUpperCase())}</span>
        <div class="message-copy">
          <strong>${escapeHtml(item.title)}</strong>
          <p>${escapeHtml(item.preview)}</p>
          ${item.unread ? `<span class="message-tag">Unread</span>` : ""}
        </div>
        <span class="message-time">${escapeHtml(item.time)}</span>
      `;
      refs.messageFeed.appendChild(article);
    });
  }

  function renderReservations(snapshot) {
    refs.reservationTableBody.innerHTML = "";

    if (!snapshot.reservations.length) {
      refs.reservationTableBody.innerHTML = `
        <tr>
          <td colspan="6">
            <div class="empty-state">
              <h4>No reservations to show</h4>
              <p>Bookings will appear here once properties start receiving stays.</p>
            </div>
          </td>
        </tr>
      `;
      return;
    }

    snapshot.reservations.forEach((reservation) => {
      const row = document.createElement("tr");
      row.innerHTML = `
        <td class="reservation-guest">
          <strong>${escapeHtml(reservation.guest)}</strong>
          <span class="reservation-subtext">${escapeHtml(reservation.location)}</span>
        </td>
        <td class="reservation-property">
          <strong>${escapeHtml(reservation.property)}</strong>
          <span class="reservation-subtext">${reservation.nights} night stay</span>
        </td>
        <td class="reservation-date">${formatShortDate(reservation.date)}</td>
        <td>${reservation.nights}</td>
        <td><span class="status-badge ${reservation.statusClass}">${escapeHtml(reservation.statusLabel)}</span></td>
        <td>${formatCompactCurrency(reservation.amount)}</td>
      `;
      refs.reservationTableBody.appendChild(row);
    });
  }

  function renderDashboard(snapshot) {
    renderStats(snapshot);
    renderRevenueBars(snapshot);
    renderPropertyPreviews(snapshot);
    renderActivityFeed(snapshot);
    renderMessageFeed(snapshot);
    renderReservations(snapshot);
  }

  function renderListings() {
    refs.listingGrid.innerHTML = "";

    if (!state.listings.length) {
      refs.emptyState.classList.remove("hidden");
      return;
    }

    refs.emptyState.classList.add("hidden");
    const currentUserId = getCurrentUserId();

    state.listings.forEach((listing, index) => {
      const isOwner = listing.ownerId === currentUserId;
      const imageUrl = getListingMedia(listing)[0];
      const rating = getListingRating(listing, index);
      const occupancy = getListingOccupancy(listing, index);
      const monthlyRevenue = getListingMonthlyRevenue(listing, index);
      const badge = listing.images.length === 0 ? "Needs photos" : isOwner ? "Managed by you" : "Live";

      const article = document.createElement("article");
      article.className = "listing-row-card";
      article.innerHTML = `
        <div class="listing-thumb">
          <img src="${escapeHtml(imageUrl)}" alt="${escapeHtml(listing.title)}" />
        </div>
        <div class="listing-main">
          <div class="listing-title-row">
            <h3>${escapeHtml(listing.title)}</h3>
            <span class="listing-health-badge">${escapeHtml(badge)}</span>
          </div>
          <p class="listing-subline">
            <span>${escapeHtml(listing.city || "Location pending")}</span>
            <span>${rating} rating</span>
            <span>${Math.max(1, listing.imageCount || listing.images.length || 1)} photos</span>
          </p>
          <p class="listing-row-description">${escapeHtml(getListingDescription(listing))}</p>
        </div>
        <div class="listing-metric">
          <span class="listing-meta-label">Nightly</span>
          <strong>${formatCompactCurrency(listing.price)}</strong>
        </div>
        <div class="listing-metric">
          <span class="listing-meta-label">Occupancy</span>
          <strong>${occupancy}%</strong>
        </div>
        <div class="listing-metric">
          <span class="listing-meta-label">Monthly</span>
          <strong>${formatCompactCurrency(monthlyRevenue)}</strong>
        </div>
        <div class="listing-row-actions">
          <button type="button" data-action="view" data-id="${listing.id}">View</button>
          ${isOwner ? `<button type="button" data-action="edit" data-id="${listing.id}">Quick edit</button>` : ""}
          ${isOwner ? `<button type="button" class="danger" data-action="delete" data-id="${listing.id}">Delete</button>` : ""}
        </div>
      `;

      refs.listingGrid.appendChild(article);
    });
  }

  async function loadListings(options = {}) {
    const { showSuccessMessage = false } = options;
    renderSkeletons();
    refs.emptyState.classList.add("hidden");

    try {
      const response = await App.apiRequest(`/listings${buildQueryString()}`);
      state.listings = Array.isArray(response) ? response.map(normalizeListing) : [];
      state.snapshot = buildSnapshot(state.listings);
      clearSkeletons();
      renderDashboard(state.snapshot);
      renderListings();

      if (showSuccessMessage) {
        App.showToast("Dashboard data refreshed.");
      }
    } catch (error) {
      clearSkeletons();
      state.listings = [];
      state.snapshot = createEmptySnapshot();
      renderDashboard(state.snapshot);
      refs.listingGrid.innerHTML = "";
      refs.emptyState.classList.remove("hidden");
      refs.emptyState.querySelector("h4").textContent = "Could not load listings";
      refs.emptyState.querySelector("p").textContent = error.message;
      App.showToast(error.message, "error");
    }
  }

  function resetAddImageQueue() {
    state.addFiles = [];
    refs.addImagesInput.value = "";
    renderQueuedFiles("add");
  }

  function resetUpdateImageQueue() {
    state.updateFiles = [];
    refs.updateImagesInput.value = "";
    renderQueuedFiles("update");
  }

  function updateUploadSummary(type) {
    const files = type === "add" ? state.addFiles : state.updateFiles;
    const target = type === "add" ? refs.addUploadSummary : refs.updateUploadSummary;
    target.textContent = `${files.length} file${files.length === 1 ? "" : "s"} selected`;
  }

  function renderQueuedFiles(type) {
    const files = type === "add" ? state.addFiles : state.updateFiles;
    const container = type === "add" ? refs.addPreviewList : refs.updatePreviewList;
    container.innerHTML = "";

    files.forEach((file, index) => {
      const card = document.createElement("article");
      card.className = "preview-card";
      const previewUrl = URL.createObjectURL(file);

      card.innerHTML = `
        <img src="${previewUrl}" alt="${escapeHtml(file.name)}" />
        <div class="preview-card-body">
          <strong>${escapeHtml(file.name)}</strong>
          <span>${App.fileSizeLabel(file.size)}</span>
          <button type="button">Remove</button>
        </div>
      `;

      card.querySelector("button").addEventListener("click", () => {
        if (type === "add") {
          state.addFiles.splice(index, 1);
        } else {
          state.updateFiles.splice(index, 1);
        }

        renderQueuedFiles(type);
      });

      card.querySelector("img").addEventListener("load", () => {
        URL.revokeObjectURL(previewUrl);
      });

      container.appendChild(card);
    });

    updateUploadSummary(type);
  }

  function queueFiles(type, newFiles) {
    const currentFiles = type === "add" ? state.addFiles : state.updateFiles;
    const uniqueFiles = Array.from(newFiles).filter((candidate) => !currentFiles.some((existing) =>
      existing.name === candidate.name
      && existing.size === candidate.size
      && existing.lastModified === candidate.lastModified));

    currentFiles.push(...uniqueFiles);
    renderQueuedFiles(type);
  }

  function setupDropzone(type, input, dropzone) {
    input.addEventListener("change", (event) => {
      queueFiles(type, event.target.files || []);
      input.value = "";
    });

    ["dragenter", "dragover"].forEach((eventName) => {
      dropzone.addEventListener(eventName, (event) => {
        event.preventDefault();
        dropzone.classList.add("dragover");
      });
    });

    ["dragleave", "drop"].forEach((eventName) => {
      dropzone.addEventListener(eventName, (event) => {
        event.preventDefault();
        dropzone.classList.remove("dragover");
      });
    });

    dropzone.addEventListener("drop", (event) => {
      queueFiles(type, event.dataTransfer?.files || []);
    });
  }

  async function uploadListingImages(listingId, files) {
    if (!files.length) {
      return null;
    }

    const formData = new FormData();
    files.forEach((file) => {
      formData.append("files", file);
    });

    return App.apiRequest(`/listings/${listingId}/images`, {
      method: "POST",
      body: formData
    });
  }

  async function addListing(event) {
    event.preventDefault();
    const submitButton = refs.addForm.querySelector("button[type='submit']");
    App.setButtonLoading(submitButton, true);

    try {
      const payload = {
        title: document.getElementById("add-title").value.trim(),
        city: document.getElementById("add-city").value.trim(),
        price: Number(document.getElementById("add-price").value),
        description: document.getElementById("add-description").value.trim()
      };

      const created = normalizeListing(await App.apiRequest("/listings", {
        method: "POST",
        body: JSON.stringify(payload)
      }));

      if (state.addFiles.length) {
        await uploadListingImages(created.id, state.addFiles);
      }

      refs.addForm.reset();
      resetAddImageQueue();
      showDashboardSection("listings-section", "listings");
      await loadListings();
      App.showToast("Listing created successfully.");
    } catch (error) {
      App.showToast(error.message, "error");
    } finally {
      App.setButtonLoading(submitButton, false);
    }
  }

  async function updateListing(event) {
    event.preventDefault();
    const submitButton = refs.updateForm.querySelector("button[type='submit']");
    App.setButtonLoading(submitButton, true);

    try {
      const id = Number(document.getElementById("update-id").value);
      const payload = {
        id,
        title: document.getElementById("update-title").value.trim(),
        city: document.getElementById("update-city").value.trim(),
        price: Number(document.getElementById("update-price").value),
        description: document.getElementById("update-description").value.trim()
      };

      const updated = normalizeListing(await App.apiRequest(`/listings/${id}`, {
        method: "PUT",
        body: JSON.stringify(payload)
      }));

      if (state.updateFiles.length) {
        await uploadListingImages(id, state.updateFiles);
      }

      resetUpdateImageQueue();
      await loadListingIntoUpdateForm(updated.id);
      await loadListings();
      App.showToast("Listing updated successfully.");
    } catch (error) {
      App.showToast(error.message, "error");
    } finally {
      App.setButtonLoading(submitButton, false);
    }
  }

  async function deleteListing(id) {
    const confirmed = await App.showConfirm({
      title: "Delete listing?",
      message: "This will remove the listing and all of its uploaded images.",
      confirmText: "Delete listing",
      tone: "danger"
    });

    if (!confirmed) {
      return;
    }

    try {
      await App.apiRequest(`/listings/${id}`, { method: "DELETE" });
      App.showToast("Listing deleted successfully.");
      await loadListings();

      const currentUpdateId = Number(document.getElementById("update-id").value || 0);
      if (currentUpdateId === id) {
        refs.updateForm.reset();
        refs.updateExistingImages.innerHTML = "";
        resetUpdateImageQueue();
      }
    } catch (error) {
      App.showToast(error.message, "error");
    }
  }

  async function removeExistingImage(listingId, imageId) {
    const confirmed = await App.showConfirm({
      title: "Remove this image?",
      message: "The image will be deleted from the listing gallery.",
      confirmText: "Remove image",
      tone: "danger"
    });

    if (!confirmed) {
      return;
    }

    try {
      const result = await App.apiRequest(`/listings/${listingId}/images/${imageId}`, {
        method: "DELETE"
      });

      const listing = result?.listing ? normalizeListing(result.listing) : null;
      if (listing) {
        hydrateUpdateForm(listing);
      }

      await loadListings();
      App.showToast("Image removed successfully.");
    } catch (error) {
      App.showToast(error.message, "error");
    }
  }

  function renderExistingImages(listing) {
    refs.updateExistingImages.innerHTML = "";

    if (!listing.images.length) {
      refs.updateExistingImages.innerHTML = `
        <div class="empty-state">
          <h4>No images uploaded yet</h4>
          <p>Add a few photos below to give this listing a better first impression.</p>
        </div>
      `;
      return;
    }

    listing.images.forEach((image) => {
      const card = document.createElement("article");
      card.className = "preview-card";
      card.innerHTML = `
        <img src="${escapeHtml(image.url)}" alt="Listing image" />
        <div class="preview-card-body">
          <strong>Uploaded image</strong>
          <span>${App.fileSizeLabel(image.sizeInBytes)}</span>
          <button type="button">Remove image</button>
        </div>
      `;

      card.querySelector("button").addEventListener("click", () => {
        removeExistingImage(listing.id, image.id);
      });

      refs.updateExistingImages.appendChild(card);
    });
  }

  function hydrateUpdateForm(listing) {
    document.getElementById("update-id").value = listing.id ?? "";
    document.getElementById("update-title").value = listing.title ?? "";
    document.getElementById("update-city").value = listing.city ?? "";
    document.getElementById("update-price").value = listing.price ?? "";
    document.getElementById("update-description").value = listing.description ?? "";
    renderExistingImages(listing);
  }

  async function loadListingIntoUpdateForm(id) {
    try {
      const listing = normalizeListing(await App.apiRequest(`/listings/${id}`));
      hydrateUpdateForm(listing);
      resetUpdateImageQueue();
      showPage("update-page");
      App.showToast(`Listing ${id} loaded into the editor.`);
    } catch (error) {
      App.showToast(error.message, "error");
    }
  }

  function renderModal() {
    const listing = state.modalListing;
    if (!listing) {
      return;
    }

    const media = getListingMedia(listing);
    const activeIndex = Math.max(0, Math.min(state.modalIndex, media.length - 1));
    state.modalIndex = activeIndex;

    refs.modalStage.src = media[activeIndex];
    refs.modalTitle.textContent = listing.title;
    refs.modalLocation.textContent = listing.city || "Location pending";
    refs.modalPrice.textContent = `${formatCompactCurrency(listing.price)} / night`;
    refs.modalDescription.textContent = getListingDescription(listing);
    refs.modalOwner.textContent = String(listing.ownerId);
    refs.modalCreated.textContent = formatFullDate(listing.createdAtUtc);
    refs.modalUpdated.textContent = formatFullDate(listing.updatedAtUtc);
    refs.modalEditBtn.classList.toggle("hidden", listing.ownerId !== getCurrentUserId());
    refs.modalThumbnails.innerHTML = "";

    media.forEach((imageUrl, index) => {
      const button = document.createElement("button");
      button.type = "button";
      button.classList.toggle("active", index === activeIndex);
      button.innerHTML = `<img src="${escapeHtml(imageUrl)}" alt="Listing thumbnail ${index + 1}" />`;
      button.addEventListener("click", () => {
        state.modalIndex = index;
        renderModal();
      });
      refs.modalThumbnails.appendChild(button);
    });
  }

  function openListingModal(id) {
    const listing = state.listings.find((item) => item.id === id);
    if (!listing) {
      return;
    }

    state.modalListing = listing;
    state.modalIndex = 0;
    refs.modal.classList.remove("hidden");
    refs.modal.setAttribute("aria-hidden", "false");
    renderModal();
  }

  function closeListingModal() {
    refs.modal.classList.add("hidden");
    refs.modal.setAttribute("aria-hidden", "true");
    state.modalListing = null;
    state.modalIndex = 0;
  }

  function handleOpenEditorShortcut() {
    const ownedListing = state.listings.find((listing) => listing.ownerId === getCurrentUserId());
    if (ownedListing) {
      loadListingIntoUpdateForm(ownedListing.id);
      return;
    }

    showPage("update-page");
    App.showToast("Pick or create a listing before editing.", "error");
  }

  function bindListingGridActions() {
    refs.listingGrid.addEventListener("click", async (event) => {
      const button = event.target.closest("button[data-action]");
      if (!button) {
        return;
      }

      const id = Number(button.dataset.id);
      const action = button.dataset.action;

      if (!id || !action) {
        return;
      }

      if (action === "view") {
        openListingModal(id);
        return;
      }

      if (action === "edit") {
        await loadListingIntoUpdateForm(id);
        return;
      }

      if (action === "delete") {
        await deleteListing(id);
      }
    });
  }

  function clearDashboardView() {
    state.snapshot = createEmptySnapshot();
    renderDashboard(state.snapshot);
    refs.listingGrid.innerHTML = "";
    refs.emptyState.classList.add("hidden");
    clearSkeletons();
  }

  function syncWorkspaceSearchFromFilters() {
    refs.workspaceSearchInput.value = document.getElementById("filter-title").value;
  }

  function syncFilterSearchFromWorkspace() {
    document.getElementById("filter-title").value = refs.workspaceSearchInput.value.trim();
  }

  function initializeEvents() {
    refs.navLinks.forEach((link) => {
      link.addEventListener("click", () => {
        const pageTarget = link.dataset.pageTarget || "dashboard-page";
        const sectionTarget = link.dataset.sectionTarget || "dashboard-page";
        showPage(pageTarget);
        activateNav(link.dataset.navKey || "dashboard");

        if (sectionTarget) {
          const section = document.getElementById(sectionTarget);
          if (section) {
            requestAnimationFrame(() => {
              section.scrollIntoView({ behavior: "smooth", block: "start" });
            });
          }
        }
      });
    });

    refs.workspaceSearchForm.addEventListener("submit", async (event) => {
      event.preventDefault();
      syncFilterSearchFromWorkspace();
      showDashboardSection("listings-section", "listings");
      await loadListings();
    });

    refs.filterForm.addEventListener("submit", async (event) => {
      event.preventDefault();
      syncWorkspaceSearchFromFilters();
      showDashboardSection("listings-section", "listings");
      await loadListings();
    });

    document.getElementById("filter-title").addEventListener("input", syncWorkspaceSearchFromFilters);

    refs.clearFiltersBtn.addEventListener("click", async () => {
      refs.filterForm.reset();
      refs.workspaceSearchInput.value = "";
      activateNav("dashboard");
      await loadListings();
    });

    refs.refreshBtn.addEventListener("click", async () => {
      await loadListings({ showSuccessMessage: true });
    });

    refs.dashboardAddListing.addEventListener("click", () => {
      showPage("add-page");
    });

    refs.sidebarAddListing.addEventListener("click", () => {
      showPage("add-page");
    });

    refs.dashboardOpenEditor.addEventListener("click", handleOpenEditorShortcut);
    refs.settingsOpenEditor.addEventListener("click", handleOpenEditorShortcut);

    refs.notificationsBtn.addEventListener("click", () => {
      showDashboardSection("messages-section", "messages");
    });

    refs.addForm.addEventListener("submit", addListing);
    refs.updateForm.addEventListener("submit", updateListing);
    refs.themeToggle.addEventListener("click", () => App.toggleTheme());

    setupDropzone("add", refs.addImagesInput, refs.addDropzone);
    setupDropzone("update", refs.updateImagesInput, refs.updateDropzone);
    bindListingGridActions();

    refs.modalCloseBtn.addEventListener("click", closeListingModal);
    refs.modal.addEventListener("click", (event) => {
      if (event.target.dataset.closeModal === "true") {
        closeListingModal();
      }
    });

    refs.modalPrevBtn.addEventListener("click", () => {
      if (!state.modalListing) {
        return;
      }

      const media = getListingMedia(state.modalListing);
      state.modalIndex = (state.modalIndex - 1 + media.length) % media.length;
      renderModal();
    });

    refs.modalNextBtn.addEventListener("click", () => {
      if (!state.modalListing) {
        return;
      }

      const media = getListingMedia(state.modalListing);
      state.modalIndex = (state.modalIndex + 1) % media.length;
      renderModal();
    });

    refs.modalEditBtn.addEventListener("click", async () => {
      if (!state.modalListing) {
        return;
      }

      closeListingModal();
      await loadListingIntoUpdateForm(state.modalListing.id);
    });
  }

  function initializeSession() {
    hydrateProfile();
    showPage("dashboard-page");
    activateNav("dashboard");
    loadListings();
  }

  function clearSessionUI() {
    state.listings = [];
    refs.addForm.reset();
    refs.updateForm.reset();
    refs.workspaceSearchInput.value = "";
    refs.filterForm.reset();
    refs.updateExistingImages.innerHTML = "";
    resetAddImageQueue();
    resetUpdateImageQueue();
    closeListingModal();
    clearDashboardView();
    showPage("dashboard-page");
    activateNav("dashboard");
  }

  initializeEvents();

  window.AirbnbDashboard = {
    initializeSession,
    clearSessionUI,
    loadListings,
    loadListingIntoUpdateForm,
    showPage
  };
})();
