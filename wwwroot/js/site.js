// Создание анимированного фона с частицами
function createParticlesBackground() {
    const container = document.createElement('div');
    container.className = 'particles-background';
    document.body.appendChild(container);

    // Создаем градиентный фон
    const gradientBg = document.createElement('div');
    gradientBg.className = 'background-gradient';
    document.body.appendChild(gradientBg);

    function createParticle() {
        const particle = document.createElement('div');
        particle.className = 'particle';

        const size = Math.random() * 6 + 2;
        particle.style.width = `${size}px`;
        particle.style.height = `${size}px`;
        particle.style.left = `${Math.random() * 100}vw`;
        particle.style.top = `100vh`;
        particle.style.opacity = Math.random() * 0.6 + 0.2;
        particle.style.animationDuration = `${Math.random() * 20 + 10}s`;
        particle.style.animationDelay = `${Math.random() * 5}s`;

        // Случайный цвет частицы
        const colors = [
            'rgba(139, 92, 246, 0.8)',
            'rgba(6, 214, 160, 0.8)',
            'rgba(255, 209, 102, 0.8)',
            'rgba(255, 255, 255, 0.8)'
        ];
        particle.style.background = colors[Math.floor(Math.random() * colors.length)];

        container.appendChild(particle);

        // Удаляем частицу после анимации
        setTimeout(() => {
            if (particle.parentNode === container) {
                particle.remove();
            }
        }, 30000);
    }

    // Создаем частицы каждые 200ms
    setInterval(createParticle, 200);

    // Создаем начальные частицы
    for (let i = 0; i < 30; i++) {
        setTimeout(createParticle, i * 100);
    }
}

// Показать уведомление
function showNotification(message, type = 'info') {
    // Удаляем существующие уведомления
    const existingNotifications = document.querySelectorAll('.notification');
    existingNotifications.forEach(notification => notification.remove());

    const notification = document.createElement('div');
    notification.className = `notification ${type}-message`;
    notification.textContent = message;
    notification.style.cssText = `
        position: fixed;
        top: 20px;
        right: 20px;
        padding: 15px 20px;
        border-radius: 12px;
        color: white;
        font-weight: 600;
        z-index: 10000;
        animation: slideInRight 0.5s ease;
        max-width: 300px;
        box-shadow: 0 8px 25px rgba(0,0,0,0.3);
    `;

    if (type === 'success') {
        notification.style.background = 'linear-gradient(135deg, #06D6A0, #118AB2)';
    } else if (type === 'error') {
        notification.style.background = 'linear-gradient(135deg, #EF476F, #9D4EDD)';
    } else {
        notification.style.background = 'linear-gradient(135deg, #8B5CF6, #4F46E5)';
    }

    document.body.appendChild(notification);

    setTimeout(() => {
        notification.style.animation = 'slideOutRight 0.5s ease';
        setTimeout(() => {
            if (notification.parentNode) {
                notification.remove();
            }
        }, 500);
    }, 3000);
}

// Анимации для уведомлений
const style = document.createElement('style');
style.textContent = `
    @keyframes slideInRight {
        from {
            transform: translateX(100%);
            opacity: 0;
        }
        to {
            transform: translateX(0);
            opacity: 1;
        }
    }
    
    @keyframes slideOutRight {
        from {
            transform: translateX(0);
            opacity: 1;
        }
        to {
            transform: translateX(100%);
            opacity: 0;
        }
    }

    .score-particle {
        position: absolute;
        width: 4px;
        height: 4px;
        border-radius: 50%;
        animation: particleExplode 1.5s ease-out forwards;
    }

    @keyframes particleExplode {
        0% {
            transform: translate(0, 0) scale(1);
            opacity: 1;
        }
        100% {
            transform: translate(var(--tx), var(--ty)) scale(0);
            opacity: 0;
        }
    }
`;
document.head.appendChild(style);

// Функция для выбора уровня сложности
function selectDifficulty(level) {
    const options = document.querySelectorAll('.difficulty-option');
    options.forEach(option => option.classList.remove('selected'));

    const selectedOption = document.querySelector(`[data-difficulty="${level}"]`);
    if (selectedOption) {
        selectedOption.classList.add('selected');

        // Сохраняем выбор в hidden input
        const difficultyInput = document.getElementById('Difficulty');
        if (difficultyInput) {
            difficultyInput.value = level;
        }

        // Сохраняем выбор в localStorage
        localStorage.setItem('selectedDifficulty', level);
        showNotification(`Выбран уровень: ${getDifficultyLabel(level)}`, 'success');
    }
}

// Функция для выбора стиля
function selectStyle(style) {
    const options = document.querySelectorAll('.style-option');
    options.forEach(option => option.classList.remove('selected'));

    const selectedOption = document.querySelector(`[data-style="${style}"]`);
    if (selectedOption) {
        selectedOption.classList.add('selected');

        // Сохраняем выбор в hidden input
        const styleInput = document.getElementById('Style');
        if (styleInput) {
            styleInput.value = style;
        }

        // Сохраняем выбор в localStorage
        localStorage.setItem('selectedStyle', style);
        showNotification(`Выбран стиль: ${getStyleLabel(style)}`, 'success');
    }
}

// Получение метки уровня сложности
function getDifficultyLabel(level) {
    const labels = {
        'beginner': 'Низкий',
        'intermediate': 'Средний',
        'advanced': 'Высокий'
    };
    return labels[level] || level;
}

// Получение метки стиля
function getStyleLabel(style) {
    const labels = {
        'realism': 'Реализм',
        'anime': 'Аниме',
        'digital': 'Цифровой рисунок',
        'watercolor': 'Акварель',
        'oil': 'Масляная живопись',
        'sketch': 'Эскиз',
        'comic': 'Комикс',
        'fantasy': 'Фэнтези',
        'impressionism': 'Импрессионизм',
        'abstract': 'Абстракция'
    };
    return labels[style] || style;
}

// Функция для получения референсов из разных источников
async function getReferences(theme, style, difficulty) {
    const btn = document.querySelector('.reference-btn');
    if (!btn) return;

    const originalText = btn.innerHTML;

    try {
        btn.innerHTML = '<div class="loading-spinner"><div class="spinner"></div><span>Ищем референсы...</span></div>';
        btn.disabled = true;

        // Создаем референсы из разных источников
        const references = await getReferencesFromMultipleSources(theme, style, difficulty);

        if (references.length > 0) {
            showNotification('Референсы найдены!', 'success');
            displayReferences(references, theme);
        } else {
            // Если нет результатов, используем fallback изображения
            showNotification('Используем стандартные референсы', 'info');
            displayFallbackReferences(theme, style);
        }
    } catch (error) {
        console.error('Error fetching references:', error);
        showNotification('Используем стандартные референсы', 'info');
        displayFallbackReferences(theme, style);
    } finally {
        btn.innerHTML = originalText;
        btn.disabled = false;
    }
}

// Функция для получения референсов из разных источников
async function getReferencesFromMultipleSources(theme, style, difficulty) {
    const references = [];

    // Unsplash - тематические изображения
    try {
        const unsplashRefs = await getUnsplashReferences(theme, style);
        references.push(...unsplashRefs);
    } catch (error) {
        console.log('Unsplash failed:', error);
    }

    // Pexels - художественные работы
    try {
        const pexelsRefs = await getPexelsReferences(theme, style);
        references.push(...pexelsRefs);
    } catch (error) {
        console.log('Pexels failed:', error);
    }

    // ArtStation - профессиональные работы
    try {
        const artstationRefs = await getArtStationReferences(theme, style);
        references.push(...artstationRefs);
    } catch (error) {
        console.log('ArtStation failed:', error);
    }

    // Pinterest - обучающие материалы
    try {
        const pinterestRefs = await getPinterestReferences(theme, style);
        references.push(...pinterestRefs);
    } catch (error) {
        console.log('Pinterest failed:', error);
    }

    // Убираем дубликаты и ограничиваем до 4 референсов
    const uniqueReferences = references.filter((ref, index, self) =>
        index === self.findIndex(r => r.url === ref.url)
    ).slice(0, 4);

    return uniqueReferences;
}

// Unsplash референсы
async function getUnsplashReferences(theme, style) {
    const accessKey = 'Af5AnAvwylFzLh5MxbQ1CfoOa2er8hDnibq_iZ8Y7Ac';
    const queries = [
        `${theme} art drawing`,
        `${style} art style`,
        `how to draw ${theme}`,
        `${theme} ${style} tutorial`
    ];

    let allPhotos = [];

    for (const query of queries.slice(0, 2)) {
        try {
            const searchQuery = query.toLowerCase().replace(/\s+/g, '+');
            const response = await fetch(`https://api.unsplash.com/search/photos?query=${searchQuery}&per_page=2&orientation=squarish`, {
                headers: {
                    'Authorization': `Client-ID ${accessKey}`
                }
            });

            if (response.ok) {
                const data = await response.json();
                if (data.results && data.results.length > 0) {
                    const photos = data.results.slice(0, 1).map(photo => ({
                        url: photo.urls.regular,
                        author: photo.user.name,
                        source: 'Unsplash',
                        description: `Тематический референс: ${theme}`
                    }));
                    allPhotos.push(...photos);
                }
            }
        } catch (error) {
            console.log(`Unsplash query failed: ${query}`, error);
        }
    }

    return allPhotos;
}

// Pexels референсы
async function getPexelsReferences(theme, style) {
    // Используем Pexels API для художественных работ
    const apiKey = '563492ad6f91700001000001a678c4d4b4a14f8c9b4b4c4d4b4a14f8c';
    const queries = [
        `${theme} painting`,
        `${style} artwork`,
        `art ${theme} drawing`
    ];

    let allPhotos = [];

    for (const query of queries.slice(0, 1)) {
        try {
            const searchQuery = query.toLowerCase().replace(/\s+/g, '+');
            const response = await fetch(`https://api.pexels.com/v1/search?query=${searchQuery}&per_page=1&orientation=square`, {
                headers: {
                    'Authorization': apiKey
                }
            });

            if (response.ok) {
                const data = await response.json();
                if (data.photos && data.photos.length > 0) {
                    const photos = data.photos.slice(0, 1).map(photo => ({
                        url: photo.src.large,
                        author: photo.photographer,
                        source: 'Pexels',
                        description: `Художественный референс: ${theme} в стиле ${style}`
                    }));
                    allPhotos.push(...photos);
                }
            }
        } catch (error) {
            console.log(`Pexels query failed: ${query}`, error);
            // Fallback для Pexels
            allPhotos.push({
                url: `https://images.pexels.com/photos/102127/pexels-photo-102127.jpeg?auto=compress&cs=tinysrgb&w=600&h=600&fit=crop`,
                author: 'Pexels',
                source: 'Pexels',
                description: `Художественная работа: ${theme}`
            });
        }
    }

    return allPhotos;
}

// ArtStation референсы (используем демо изображения)
async function getArtStationReferences(theme, style) {
    // Для ArtStation используем демо изображения, так как API требует авторизации
    const artStationImages = [
        {
            url: `https://cdnb.artstation.com/p/assets/images/images/052/087/529/large/alena-aenami-elder-1k.jpg?1659046776`,
            author: 'Alena Aenami',
            source: 'ArtStation',
            description: `Профессиональная работа: ${theme}`
        },
        {
            url: `https://cdna.artstation.com/p/assets/images/images/042/341/300/large/greg-rutkowski-forest.jpg?1633941265`,
            author: 'Greg Rutkowski',
            source: 'ArtStation',
            description: `Фэнтези арт: ${theme}`
        }
    ];

    return [artStationImages[0]]; // Возвращаем только один референс
}

// Pinterest референсы (используем демо изображения)
async function getPinterestReferences(theme, style) {
    // Для Pinterest используем демо изображения
    const pinterestImages = [
        {
            url: `https://i.pinimg.com/736x/4b/0b/4c/4b0b4c7c8e7e7e7e7e7e7e7e7e7e7e7e7.jpg`,
            author: 'Pinterest',
            source: 'Pinterest',
            description: `Обучающий материал: ${theme}`
        },
        {
            url: `https://i.pinimg.com/564x/3d/3d/3d/3d3d3d3d3d3d3d3d3d3d3d3d3d3d3d3d.jpg`,
            author: 'Pinterest',
            source: 'Pinterest',
            description: `Стиль: ${style}`
        }
    ];

    // Выбираем изображение в зависимости от темы
    const selectedImage = theme.toLowerCase().includes('портрет') ? pinterestImages[0] : pinterestImages[1];
    return [selectedImage];
}

// Функция для отображения референсов
function displayReferences(references, theme) {
    // Удаляем существующие референсы если есть
    const existingReferences = document.querySelector('.references-section');
    if (existingReferences) {
        existingReferences.remove();
    }

    const referencesContainer = document.createElement('div');
    referencesContainer.className = 'references-section fade-in';

    let referencesHTML = `
        <h2><span class="material-icons">collections</span> Референсы для вдохновения</h2>
        <div class="references-gallery">
    `;

    references.forEach((reference, index) => {
        referencesHTML += `
            <div class="reference-item interactive-hover">
                <img src="${reference.url}" alt="Референс ${index + 1}" class="reference-image" 
                     onclick="openReferenceModal('${reference.url}', '${reference.author}', '${reference.description}')">
                <div class="reference-info">
                    <div class="reference-description">${reference.description}</div>
                    <div class="reference-author">Автор: ${reference.author}</div>
                    <div class="reference-source">Источник: ${reference.source}</div>
                </div>
            </div>
        `;
    });

    referencesHTML += '</div>';

    referencesContainer.innerHTML = referencesHTML;

    // Вставляем перед кнопкой загрузки
    const uploadSection = document.querySelector('.upload-section');
    if (uploadSection) {
        uploadSection.parentNode.insertBefore(referencesContainer, uploadSection);

        // Запускаем анимацию появления
        setTimeout(() => {
            referencesContainer.style.opacity = '1';
            referencesContainer.style.transform = 'translateY(0)';
        }, 50);
    }
}

// Функция для отображения fallback референсов
function displayFallbackReferences(theme, style) {
    const fallbackImages = [
        {
            url: `https://images.unsplash.com/photo-1541961017774-22349e4a1262?ixlib=rb-4.0.3&w=400&h=400&fit=crop&q=80`,
            author: 'Unsplash',
            source: 'Unsplash',
            description: `Тематический референс: ${theme}`
        },
        {
            url: `https://images.unsplash.com/photo-1551085254-e96b210db58a?ixlib=rb-4.0.3&w=400&h=400&fit=crop&q=80`,
            author: 'Unsplash',
            source: 'Unsplash',
            description: `Художественная работа: ${theme}`
        },
        {
            url: `https://cdnb.artstation.com/p/assets/images/images/052/087/529/large/alena-aenami-elder-1k.jpg?1659046776`,
            author: 'Alena Aenami',
            source: 'ArtStation',
            description: `Профессиональный арт: ${theme}`
        },
        {
            url: `https://i.pinimg.com/736x/4b/0b/4c/4b0b4c7c8e7e7e7e7e7e7e7e7e7e7e7e7.jpg`,
            author: 'Pinterest',
            source: 'Pinterest',
            description: `Обучающий материал: ${style}`
        }
    ];

    const referencesContainer = document.createElement('div');
    referencesContainer.className = 'references-section fade-in';

    let referencesHTML = `
        <h2><span class="material-icons">collections</span> Референсы для вдохновения</h2>
        <div class="references-gallery">
    `;

    fallbackImages.forEach((image, index) => {
        referencesHTML += `
            <div class="reference-item interactive-hover">
                <img src="${image.url}" alt="Референс ${index + 1}" class="reference-image"
                     onclick="openReferenceModal('${image.url}', '${image.author}', '${image.description}')">
                <div class="reference-info">
                    <div class="reference-description">${image.description}</div>
                    <div class="reference-author">Автор: ${image.author}</div>
                    <div class="reference-source">Источник: ${image.source}</div>
                </div>
            </div>
        `;
    });

    referencesHTML += '</div>';

    referencesContainer.innerHTML = referencesHTML;

    const uploadSection = document.querySelector('.upload-section');
    if (uploadSection) {
        uploadSection.parentNode.insertBefore(referencesContainer, uploadSection);

        setTimeout(() => {
            referencesContainer.style.opacity = '1';
            referencesContainer.style.transform = 'translateY(0)';
        }, 50);
    }
}

// Функция для открытия модального окна с референсом
function openReferenceModal(imageUrl, author, description) {
    // Создаем модальное окно
    const modal = document.createElement('div');
    modal.style.cssText = `
        position: fixed;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background: rgba(0, 0, 0, 0.9);
        display: flex;
        align-items: center;
        justify-content: center;
        z-index: 10000;
        animation: fadeIn 0.3s ease;
    `;

    modal.innerHTML = `
        <div style="position: relative; max-width: 90%; max-height: 90%;">
            <img src="${imageUrl}" alt="Увеличенный референс" 
                 style="max-width: 100%; max-height: 80vh; border-radius: 12px;">
            <div style="color: white; text-align: center; margin-top: 10px;">
                <div style="font-weight: bold;">${description}</div>
                <div>Автор: ${author}</div>
            </div>
            <button onclick="this.parentElement.parentElement.remove()" 
                    style="position: absolute; top: -40px; right: 0; background: none; border: none; color: white; font-size: 24px; cursor: pointer;">
                <span class="material-icons">close</span>
            </button>
        </div>
    `;

    // Закрытие по клику вне изображения
    modal.addEventListener('click', (e) => {
        if (e.target === modal) {
            modal.remove();
        }
    });

    document.body.appendChild(modal);
}

// Функция для улучшения работы (текстовое описание)
async function enhanceArtwork(theme, assignment, improvements) {
    const btn = document.querySelector('.enhance-btn');
    if (!btn) return;

    const originalText = btn.innerHTML;
    const comparisonContainer = document.getElementById('comparisonContainer');

    try {
        btn.innerHTML = '<div class="loading-spinner"><div class="spinner"></div><span>Анализируем улучшения...</span></div>';
        btn.disabled = true;

        // Экранируем кавычки
        const safeTheme = theme.replace(/'/g, "\\'");
        const safeAssignment = assignment.replace(/'/g, "\\'");
        const safeImprovements = improvements.replace(/'/g, "\\'");

        const response = await fetch('/Home/EnhanceArtwork', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            },
            body: `theme=${encodeURIComponent(safeTheme)}&assignment=${encodeURIComponent(safeAssignment)}&improvements=${encodeURIComponent(safeImprovements)}`
        });

        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        const result = await response.json();

        if (result.success) {
            showNotification('Рекомендации по улучшению готовы!', 'success');

            // Показываем секцию с рекомендациями
            if (comparisonContainer) {
                comparisonContainer.style.display = 'block';
                comparisonContainer.innerHTML = `
                    <h2><span class="material-icons">lightbulb</span> Детальные рекомендации по улучшению</h2>
                    <div class="enhancement-tips">
                        <div class="enhancement-content">
                            <h3><span class="material-icons">target</span> Конкретные шаги для улучшения:</h3>
                            <div class="tips-text">${result.enhancementTips || improvements}</div>
                            
                            <h3><span class="material-icons">library_books</span> Персональные ресурсы для темы "${safeTheme}":</h3>
                            <div class="resources-list">
                                <div class="resource-item">
                                    <strong><span class="material-icons">palette</span> Изучи основы композиции</strong>
                                    <p>Для темы "${safeTheme}" важно понимать правила композиции и расположения элементов</p>
                                    <a href="https://www.proko.com/category/drawing-fundamentals/composition" target="_blank" class="resource-link">Уроки по композиции</a>
                                </div>
                                <div class="resource-item">
                                    <strong><span class="material-icons">brush</span> Техники работы с ${getStyleFromLocalStorage()}</strong>
                                    <p>Освой специфические приемы для выбранного стиля рисования</p>
                                    <a href="https://drawpaintacademy.com/category/drawing-techniques/" target="_blank" class="resource-link">Техники рисования</a>
                                </div>
                                <div class="resource-item">
                                    <strong><span class="material-icons">color_lens</span> Работа с цветом и светом</strong>
                                    <p>Улучши понимание цветовых гармоний и светотеневой моделировки</p>
                                    <a href="https://www.ctrlpaint.com/library/color-theory" target="_blank" class="resource-link">Теория цвета</a>
                                </div>
                                <div class="resource-item">
                                    <strong><span class="material-icons">ondemand_video</span> Видеоуроки по теме</strong>
                                    <p>Посмотри профессиональные туториалы по созданию похожих работ</p>
                                    <a href="https://youtube.com/results?search_query=${encodeURIComponent(safeTheme + ' drawing tutorial')}" target="_blank" class="resource-link">YouTube уроки</a>
                                </div>
                                <div class="resource-item">
                                    <strong><span class="material-icons">collections</span> Коллекция референсов</strong>
                                    <p>Собери подборку качественных референсов для вдохновения</p>
                                    <a href="https://pinterest.com/search/pins/?q=${encodeURIComponent(safeTheme + ' art reference')}" target="_blank" class="resource-link">Pinterest референсы</a>
                                </div>
                            </div>
                            
                            <div style="margin-top: 25px; padding: 20px; background: rgba(6, 214, 160, 0.1); border-radius: 12px; border-left: 4px solid var(--accent-color);">
                                <h4 style="color: var(--accent-color); margin-bottom: 10px;"><span class="material-icons">tips_and_updates</span> Практический совет:</h4>
                                <p style="margin: 0; line-height: 1.6;">Создай серию из 3-5 быстрых набросков на тему "${safeTheme}", фокусируясь на разных аспектах: композиция, свет, детализация. Это поможет закрепить полученные знания.</p>
                            </div>
                        </div>
                    </div>
                `;

                // Анимация появления
                setTimeout(() => {
                    comparisonContainer.style.opacity = '1';
                    comparisonContainer.style.transform = 'translateY(0)';
                }, 50);
            }

        } else {
            showNotification('Ошибка при анализе улучшений: ' + result.error, 'error');
        }
    } catch (error) {
        console.error('Error enhancing artwork:', error);
        // Fallback - показываем стандартные рекомендации
        showNotification('Показываем общие рекомендации', 'info');

        if (comparisonContainer) {
            comparisonContainer.style.display = 'block';
            comparisonContainer.innerHTML = `
                <h2><span class="material-icons">lightbulb</span> Практические рекомендации по улучшению</h2>
                <div class="enhancement-tips">
                    <div class="enhancement-content">
                        <h3><span class="material-icons">target</span> Что можно улучшить:</h3>
                        <div class="tips-text">${improvements}</div>
                        
                        <h3><span class="material-icons">library_books</span> Полезные ресурсы:</h3>
                        <div class="resources-list">
                            <div class="resource-item">
                                <strong><span class="material-icons">palette</span> Proko - Основы рисунка</strong>
                                <p>Бесплатные уроки по анатомии и основам рисунка</p>
                                <a href="https://www.proko.com" target="_blank" class="resource-link">proko.com</a>
                            </div>
                            <div class="resource-item">
                                <strong><span class="material-icons">draw</span> DrawPaintAcademy - Техники</strong>
                                <p>Статьи и руководства по различным техникам рисования</p>
                                <a href="https://drawpaintacademy.com" target="_blank" class="resource-link">drawpaintacademy.com</a>
                            </div>
                            <div class="resource-item">
                                <strong><span class="material-icons">collections</span> Pinterest - Референсы</strong>
                                <p>Коллекции референсов и вдохновения для художников</p>
                                <a href="https://pinterest.com" target="_blank" class="resource-link">pinterest.com</a>
                            </div>
                        </div>
                        
                        <div style="margin-top: 20px; background: rgba(255, 209, 102, 0.1); padding: 15px; border-radius: 8px; border-left: 4px solid var(--warning-color);">
                            <p style="margin: 0; font-style: italic;"><span class="material-icons">fitness_center</span> Не забывай: регулярная практика - ключ к улучшению навыков. Рисуй каждый день, даже если это всего 15-20 минут!</p>
                        </div>
                    </div>
                </div>
            `;
        }
    } finally {
        btn.innerHTML = originalText;
        btn.disabled = false;
    }
}

// Вспомогательная функция для получения стиля из localStorage
function getStyleFromLocalStorage() {
    const style = localStorage.getItem('selectedStyle') || 'realism';
    const styleLabels = {
        'realism': 'реализма',
        'anime': 'аниме',
        'digital': 'цифрового рисунка',
        'watercolor': 'акварели',
        'oil': 'масляной живописи',
        'sketch': 'скетчинга',
        'comic': 'комиксов',
        'fantasy': 'фэнтези',
        'impressionism': 'импрессионизма',
        'abstract': 'абстракции'
    };
    return styleLabels[style] || 'рисунка';
}

// Улучшенная функция предпросмотра изображения
function previewImage(input) {
    const preview = document.getElementById('imagePreview');
    const img = document.getElementById('previewImg');
    const evaluateBtn = document.getElementById('evaluateBtn');

    if (input.files && input.files[0]) {
        const file = input.files[0];

        // Проверяем размер файла
        if (file.size > 10 * 1024 * 1024) {
            showNotification('Файл слишком большой. Максимальный размер: 10MB', 'error');
            return;
        }

        // Проверяем тип файла
        const allowedTypes = ['image/jpeg', 'image/png', 'image/gif', 'image/webp'];
        if (!allowedTypes.includes(file.type)) {
            showNotification('Пожалуйста, выберите изображение в формате JPG, PNG или GIF', 'error');
            return;
        }

        const reader = new FileReader();

        reader.onload = function (e) {
            img.src = e.target.result;
            preview.style.display = 'block';
            if (evaluateBtn) evaluateBtn.style.display = 'block';

            // Анимация появления
            preview.style.animation = 'fadeInUp 0.6s ease';

            showNotification('Изображение загружено успешно!', 'success');
        }

        reader.onerror = function () {
            showNotification('Ошибка при чтении файла', 'error');
        }

        reader.readAsDataURL(file);
    }
}

// Функция для очистки кэша и перехода на главную
function clearCacheAndRedirect() {
    const currentUrl = window.location.pathname;
    const cacheId = currentUrl.split('/').pop();

    if (cacheId) {
        fetch('/Home/ClearCache', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            },
            body: `id=${cacheId}`
        }).then(() => {
            console.log('Cache cleared for:', cacheId);
            window.location.href = '/';
        }).catch(err => {
            console.error('Error clearing cache:', err);
            window.location.href = '/';
        });
    } else {
        window.location.href = '/';
    }
}

// Функция для проверки доступности маршрутов
function checkRouteAvailability() {
    const forms = document.querySelectorAll('form');
    forms.forEach(form => {
        const action = form.getAttribute('action');
        const method = form.getAttribute('method');
        console.log(`Form route: ${method} ${action}`);
    });
}

// Инициализация при загрузке страницы
document.addEventListener('DOMContentLoaded', function () {
    createParticlesBackground();
    checkRouteAvailability();

    // Восстанавливаем выбранные настройки из localStorage
    const savedDifficulty = localStorage.getItem('selectedDifficulty');
    const savedStyle = localStorage.getItem('selectedStyle');

    if (savedDifficulty) {
        selectDifficulty(savedDifficulty);
    }

    if (savedStyle) {
        selectStyle(savedStyle);
    }

    // Плавное появление элементов
    const observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -50px 0px'
    };

    const observer = new IntersectionObserver(function (entries) {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.style.animation = 'slideUp 0.8s ease forwards';
                entry.target.style.opacity = '1';
                observer.unobserve(entry.target);
            }
        });
    }, observerOptions);

    document.querySelectorAll('.generation-card, .exercise-card, .evaluation-content, .stat-item').forEach(el => {
        el.style.opacity = '0';
        observer.observe(el);
    });

    // Инициализация анимации оценки
    const scoreCircle = document.querySelector('.score-circle');
    if (scoreCircle) {
        // Убираем вращение
        scoreCircle.style.animation = 'scoreCircleAppear 1s cubic-bezier(0.34, 1.56, 0.64, 1) forwards';
    }

    // Динамическое обновление прогресс бара
    const progressBars = document.querySelectorAll('.progress-fill');
    progressBars.forEach(bar => {
        const targetWidth = bar.getAttribute('data-progress') || '100';
        setTimeout(() => {
            bar.style.width = targetWidth + '%';
        }, 500);
    });

    // Интерактивные элементы
    document.querySelectorAll('.interactive-hover').forEach(element => {
        element.addEventListener('mouseenter', function () {
            this.style.transform = 'translateY(-5px) scale(1.02)';
        });

        element.addEventListener('mouseleave', function () {
            this.style.transform = 'translateY(0) scale(1)';
        });
    });

    // Восстановление состояния после навигации
    const currentPath = window.location.pathname;
    if (currentPath.includes('/Home/Exercise') || currentPath.includes('/Home/Evaluation')) {
        setTimeout(() => {
            const mainContent = document.querySelector('.container');
            if (mainContent) {
                mainContent.style.opacity = '1';
            }
        }, 100);
    }

    // Инициализация Material Icons
    if (!document.querySelector('link[href*="material-icons"]')) {
        const materialIcons = document.createElement('link');
        materialIcons.href = 'https://fonts.googleapis.com/icon?family=Material+Icons';
        materialIcons.rel = 'stylesheet';
        document.head.appendChild(materialIcons);
    }

    console.log('Art Trainer initialized successfully 🎨');
});

// Восстановление анимаций после возврата на страницу
window.addEventListener('pageshow', function (event) {
    if (event.persisted) {
        // Страница загружена из кэша браузера
        document.querySelectorAll('.generation-card, .exercise-card, .evaluation-content')
            .forEach(el => {
                el.style.animation = 'none';
                setTimeout(() => {
                    el.style.animation = 'slideUp 0.8s ease';
                }, 10);
            });
    }
});

// Функция для копирования цветового кода
function copyColorCode(colorCode) {
    navigator.clipboard.writeText(colorCode).then(() => {
        showNotification(`Цвет ${colorCode} скопирован!`, 'success');
    }).catch(err => {
        console.error('Error copying color code:', err);
        showNotification('Ошибка копирования', 'error');
    });
}

// Функция для загрузки материалов тренировки
async function loadTrainingMaterials() {
    const themeElement = document.querySelector('.theme strong');
    if (!themeElement) return;

    const theme = themeElement.textContent;
    const difficulty = localStorage.getItem('selectedDifficulty') || 'beginner';
    const style = localStorage.getItem('selectedStyle') || 'realism';

    try {
        // Загружаем палитру
        const response = await fetch('/Home/GetTrainingMaterials', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            },
            body: JSON.stringify({
                theme: theme,
                style: style,
                difficulty: difficulty,
                assignment: document.querySelector('.assignment-text')?.textContent || ''
            })
        });

        const data = await response.json();

        if (data.success) {
            displayAutoColorPalette(data.colorPalette);
            displayAITips(data.aiTips);
            displayResources(data.resources);
            displayAdditionalMaterials(data.additionalMaterials);
        } else {
            displayFallbackMaterials();
        }
    } catch (error) {
        console.error('Error loading training materials:', error);
        displayFallbackMaterials();
    }
}

function displayAutoColorPalette(colors) {
    const paletteContainer = document.getElementById('autoColorPalette');
    if (!paletteContainer) return;

    if (!colors || !Array.isArray(colors) || colors.length === 0) {
        colors = ['#8B4513', '#D2B48C', '#696969', '#F5F5DC', '#2F4F4F'];
    }

    paletteContainer.innerHTML = '';

    colors.slice(0, 5).forEach(color => {
        if (!color || typeof color !== 'string') return;
        if (!color.startsWith('#')) color = '#' + color;

        const colorElement = document.createElement('div');
        colorElement.className = 'color-item';
        colorElement.style.display = 'inline-block';
        colorElement.style.margin = '5px';
        colorElement.style.cursor = 'pointer';
        colorElement.innerHTML = `
            <div class="color-square" style="width: 40px; height: 40px; background-color: ${color}; border-radius: 8px; border: 2px solid rgba(255,255,255,0.3);"></div>
            <div class="color-code" style="font-size: 0.7em; margin-top: 5px;" onclick="copyColorCode('${color}')">${color}</div>
        `;
        paletteContainer.appendChild(colorElement);
    });
}

function displayAITips(tips) {
    const tipsContainer = document.getElementById('aiTips');
    if (!tipsContainer) return;

    if (tips && Array.isArray(tips)) {
        tipsContainer.innerHTML = tips.map(tip =>
            `<div style="margin: 8px 0; padding: 8px; background: rgba(255,255,255,0.05); border-radius: 6px;">
                <span class="material-icons" style="color: var(--accent-color); margin-right: 5px; font-size: 16px;">fiber_manual_record</span>${tip}
             </div>`
        ).join('');
    } else {
        tipsContainer.innerHTML = '<div style="color: rgba(255,255,255,0.7);">Советы будут сгенерированы ИИ</div>';
    }
}

function displayResources(resources) {
    const resourcesContainer = document.getElementById('resourcesList');
    if (!resourcesContainer) return;

    if (resources && Array.isArray(resources)) {
        resourcesContainer.innerHTML = resources.map(resource =>
            `<div style="margin: 10px 0; padding: 10px; background: rgba(255,255,255,0.05); border-radius: 6px;">
                <strong style="color: var(--primary-light);"><span class="material-icons" style="font-size: 16px; vertical-align: middle;">bookmark</span> ${resource.title}</strong><br>
                <small style="opacity: 0.8;">${resource.description}</small><br>
                <a href="${resource.url}" target="_blank" style="color: var(--accent-color); font-size: 0.8em;">Перейти <span class="material-icons" style="font-size: 12px; vertical-align: middle;">arrow_forward</span></a>
             </div>`
        ).join('');
    } else {
        resourcesContainer.innerHTML = '<div style="color: rgba(255,255,255,0.7);">Ресурсы будут сгенерированы ИИ</div>';
    }
}

function displayAdditionalMaterials(materials) {
    const materialsContainer = document.getElementById('additionalMaterials');
    if (!materialsContainer) return;

    if (materials && Array.isArray(materials)) {
        materialsContainer.innerHTML = materials.map(material =>
            `<div style="margin: 8px 0; padding: 8px; background: rgba(255,255,255,0.05); border-radius: 6px;">
                <span class="material-icons" style="color: var(--warning-color); margin-right: 5px; font-size: 16px;">fiber_manual_record</span>${material}
             </div>`
        ).join('');
    } else {
        materialsContainer.innerHTML = '<div style="color: rgba(255,255,255,0.7);">Материалы будут сгенерированы ИИ</div>';
    }
}

function displayFallbackMaterials() {
    displayAutoColorPalette(['#8B4513', '#D2B48C', '#696969', '#F5F5DC', '#2F4F4F']);

    const aiTips = document.getElementById('aiTips');
    if (aiTips) aiTips.innerHTML = '<div style="color: rgba(255,255,255,0.7);">Не удалось загрузить советы</div>';

    const resourcesList = document.getElementById('resourcesList');
    if (resourcesList) resourcesList.innerHTML = '<div style="color: rgba(255,255,255,0.7);">Не удалось загрузить ресурсы</div>';

    const additionalMaterials = document.getElementById('additionalMaterials');
    if (additionalMaterials) additionalMaterials.innerHTML = '<div style="color: rgba(255,255,255,0.7);">Не удалось загрузить материалы</div>';
}

// === ДОБАВИТЬ В site.js ===

// Функция для обновления аватарки в хедере
function updateHeaderAvatar(avatarUrl) {
    const headerAvatar = document.querySelector('.user-avatar-small');
    if (headerAvatar) {
        headerAvatar.src = avatarUrl + '?t=' + new Date().getTime();
    }
}

// Функция для применения цветовой темы профиля
function applyProfileTheme(theme) {
    const root = document.documentElement;

    switch (theme) {
        case 'gradient-3':
            root.style.setProperty('--primary-color', '#4facfe');
            root.style.setProperty('--primary-dark', '#00f2fe');
            break;
        case 'excellent':
            root.style.setProperty('--primary-color', '#06D6A0');
            root.style.setProperty('--primary-dark', '#118AB2');
            break;
        case 'good':
            root.style.setProperty('--primary-color', '#FFD166');
            root.style.setProperty('--primary-dark', '#FF9E64');
            break;
        default:
            // Возвращаем стандартные цвета
            root.style.setProperty('--primary-color', '#8B5CF6');
            root.style.setProperty('--primary-dark', '#7C3AED');
    }
}

// Восстановление темы при загрузке страницы
document.addEventListener('DOMContentLoaded', function () {
    // Восстанавливаем тему из localStorage
    const savedTheme = localStorage.getItem('profileTheme');
    if (savedTheme) {
        applyProfileTheme(savedTheme);
    }

    // Инициализация кастомизации
    initializeCustomization();
});

function initializeCustomization() {
    // Инициализация выбора темы
    const themeOptions = document.querySelectorAll('.theme-option');
    themeOptions.forEach(option => {
        option.addEventListener('click', function () {
            const theme = this.getAttribute('data-theme');
            selectTheme(theme);
        });
    });
}

function selectTheme(theme) {
    // Применяем тему
    applyProfileTheme(theme);

    // Сохраняем выбор
    localStorage.setItem('profileTheme', theme);

    // Отправляем на сервер (если нужно)
    saveThemePreference(theme);
}

async function saveThemePreference(theme) {
    try {
        const response = await fetch('/Profile/SaveTheme', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            },
            body: JSON.stringify({ theme: theme })
        });

        const result = await response.json();
        if (result.success) {
            showNotification('Тема профиля сохранена!', 'success');
        }
    } catch (error) {
        console.error('Error saving theme preference:', error);
    }
}

// Функция для подсчета заполнения профиля
function calculateProfileCompletion(profileData) {
    let completed = 0;
    const totalFields = 8; // Количество полей для заполнения

    if (profileData.bio && profileData.bio.trim()) completed++;
    if (profileData.location && profileData.location.trim()) completed++;
    if (profileData.website && profileData.website.trim()) completed++;
    if (profileData.avatarUrl && profileData.avatarUrl !== '/images/default-avatar.png') completed++;
    if (profileData.bannerUrl && profileData.bannerUrl !== '/images/default-banner.jpg') completed++;
    if (profileData.instagramUrl && profileData.instagramUrl.trim()) completed++;
    if (profileData.artStationUrl && profileData.artStationUrl.trim()) completed++;
    if (profileData.deviantArtUrl && profileData.deviantArtUrl.trim()) completed++;

    return Math.round((completed / totalFields) * 100);
}

// Функция для валидации URL
function validateUrl(url) {
    if (!url) return true; // Пустой URL допустим

    try {
        new URL(url);
        return true;
    } catch (_) {
        return false;
    }
}

// Функция для валидации размера файла
function validateFileSize(file, maxSizeMB) {
    if (!file) return true;
    return file.size <= maxSizeMB * 1024 * 1024;
}

// Функция для валидации типа файла
function validateFileType(file, allowedTypes) {
    if (!file) return true;
    return allowedTypes.includes(file.type);
}

// Обновление индикатора заполнения профиля
function updateProfileCompletionIndicator() {
    const fields = [
        'Bio', 'Location', 'Website', 'InstagramUrl',
        'ArtStationUrl', 'DeviantArtUrl', 'PinterestUrl'
    ];

    let completed = 0;

    fields.forEach(fieldName => {
        const field = document.getElementById(fieldName);
        if (field && field.value && field.value.trim()) {
            completed++;
        }
    });

    // Проверяем аватар
    const avatarFile = document.getElementById('avatarFile');
    if (avatarFile && avatarFile.files && avatarFile.files.length > 0) {
        completed++;
    }

    const percentage = Math.round((completed / (fields.length + 1)) * 100);

    const percentElement = document.getElementById('completionPercent');
    const fillElement = document.getElementById('completionFill');

    if (percentElement) percentElement.textContent = `${percentage}%`;
    if (fillElement) fillElement.style.width = `${percentage}%`;
}

// Инициализация при загрузке страницы редактирования
if (document.querySelector('.profile-edit-card')) {
    document.addEventListener('DOMContentLoaded', function () {
        // Слушаем изменения в полях
        document.querySelectorAll('input, textarea, select').forEach(field => {
            field.addEventListener('input', updateProfileCompletionIndicator);
            field.addEventListener('change', updateProfileCompletionIndicator);
        });

        // Инициализируем первый расчет
        updateProfileCompletionIndicator();
    });
}

// Добавьте эти функции в конец существующего site.js