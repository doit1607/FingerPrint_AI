// ===== HYBRID PROFESSIONAL RESULT PAGE JAVASCRIPT =====
let resultChart = null;
let sessionId = null;
let testId = null;
let currentResultData = null;

// ===== HELPER FUNCTIONS =====
function parseJSONArray(input) {
    if (!input) return [];
    if (Array.isArray(input)) return input;

    if (typeof input === 'string') {
        const trimmed = input.trim();
        try {
            return JSON.parse(trimmed);
        } catch (error) {
            if (trimmed.startsWith('[') && trimmed.endsWith(']')) {
                try {
                    const fixedJson = trimmed.replace(/'/g, '"');
                    return JSON.parse(fixedJson);
                } catch (e2) {
                    console.warn('Không thể parse JSON:', input);
                }
            }
        }
    }
    return [];
}

// ===== LOAD RESULT FROM API =====
async function loadResult(sessionIdParam) {
    try {
        console.log('📥 Loading result for session:', sessionIdParam);

        // Show loading state
        showLoadingState();

        const response = await fetch(`/Result/GetResult?sessionId=${sessionIdParam}`);

        if (!response.ok) {
            throw new Error(`HTTP ${response.status}: ${response.statusText}`);
        }

        const result = await response.json();
        console.log('📦 Result data:', result);

        if (result.success && result.data) {
            currentResultData = result.data;
            displayResult(result.data);
        } else {
            showError(result.message || 'Không thể tải kết quả');
        }
    } catch (error) {
        console.error('❌ Error loading result:', error);
        showError('Không thể tải kết quả. Vui lòng thử lại!');
    }
}

function showLoadingState() {
    const mainWrapper = document.querySelector('.result-main-wrapper');
    if (mainWrapper) {
        mainWrapper.innerHTML = `
            <div style="text-align: center; padding: 4rem 2rem;">
                <div class="ai-loader" style="margin: 0 auto 1rem;"></div>
                <p style="color: var(--text-secondary);">Đang tải kết quả của bạn...</p>
            </div>
        `;
    }
}

function showError(message) {
    const mainWrapper = document.querySelector('.result-main-wrapper');
    if (mainWrapper) {
        mainWrapper.innerHTML = `
            <div class="error-container" style="text-align: center; padding: 4rem 2rem; background: var(--bg-white); border-radius: var(--border-radius-lg); box-shadow: var(--shadow-md);">
                <div style="font-size: 4rem; margin-bottom: 1.5rem; opacity: 0.5;">⚠️</div>
                <h2 style="font-size: 1.5rem; font-weight: 700; margin-bottom: 1rem; color: var(--text-primary);">${message}</h2>
                <button onclick="window.location.href='/'" 
                        class="action-btn primary" style="margin-top: 1.5rem;">
                    Về trang chủ
                </button>
            </div>
        `;
    }
}

function displayResult(data) {
    const titleElement = document.getElementById('testNameDisplay');
    const subtitleElement = document.getElementById('resultSubtitle');

    if (titleElement) {
        titleElement.textContent = data.testName ;
        titleElement.classList.remove('loading-text');
    }

    if (subtitleElement) {
        subtitleElement.textContent = data.resultSummary || data.resultTypeCode || '';
    }

    updateHeaderStats(data);

    const categoryCode = data.categoryCode || 'GENERAL';

    switch (categoryCode.toUpperCase()) {
        case 'MBTI':
        case 'PERSONALITY':
            displayMBTIResult(data);
            break;
        case 'VARK':
            displayVARKResult(data);
            break;
        case 'IQ':
        case 'INTELLIGENCE':
            displayIQResult(data);
            break;
        case 'EQ':
        case 'EMOTIONAL':
            displayEQResult(data);
            break;
        default:
            displayGeneralResult(data);
            break;
    }
}

// ===== UPDATE HEADER STATS =====
function updateHeaderStats(data) {
    const headerStatsContainer = document.getElementById('headerStats');
    if (!headerStatsContainer) return;

    const completionRate = data.completionRate ||
        (data.totalQuestions > 0 ? Math.round((data.answeredQuestions / data.totalQuestions) * 100) : 0);

    const timeMinutes = Math.floor(data.timeSpent / 60);
    const timeSeconds = data.timeSpent % 60;

    headerStatsContainer.innerHTML = `
        <div class="header-stat-item fade-in">
            <span class="header-stat-value">${data.totalScore || 0}</span>
            <span class="header-stat-label">Điểm số</span>
            <span class="header-stat-sublabel">Tổng điểm</span>
        </div>
        <div class="header-stat-item fade-in" style="animation-delay: 0.1s;">
            <span class="header-stat-value">${data.answeredQuestions}/${data.totalQuestions}</span>
            <span class="header-stat-label">Câu hỏi</span>
            <span class="header-stat-sublabel">Đã trả lời</span>
        </div>
        <div class="header-stat-item fade-in" style="animation-delay: 0.2s;">
            <span class="header-stat-value">${completionRate}%</span>
            <span class="header-stat-label">Hoàn thành</span>
            <span class="header-stat-sublabel">Tỷ lệ</span>
        </div>
        <div class="header-stat-item fade-in" style="animation-delay: 0.3s;">
            <span class="header-stat-value">${timeMinutes}:${String(timeSeconds).padStart(2, '0')}</span>
            <span class="header-stat-label">Thời gian</span>
            <span class="header-stat-sublabel">Phút</span>
        </div>
    `;
}

// ===== VARK RESULT DISPLAY =====
function displayVARKResult(data) {
    let details = data.detailedResults || [];
    const dimensions = data.dimensionScores || {};
    const pType = data.personalityType || {};

    // Calculate VARK breakdown if not provided
    if (details.length === 0 && Object.keys(dimensions).length > 0) {
        const totalScore = (dimensions.V || 0) + (dimensions.A || 0) + (dimensions.R || 0) + (dimensions.K || 0);
        if (totalScore > 0) {
            details = [
                { typeCode: 'V', typeName: 'Visual (Hình ảnh)', score: dimensions.V || 0 },
                { typeCode: 'A', typeName: 'Aural (Âm thanh)', score: dimensions.A || 0 },
                { typeCode: 'R', typeName: 'Read/Write (Đọc/Viết)', score: dimensions.R || 0 },
                { typeCode: 'K', typeName: 'Kinesthetic (Vận động)', score: dimensions.K || 0 }
            ];
            details.forEach(item => {
                item.percentage = Math.round((item.score / totalScore) * 100);
            });
            details.sort((a, b) => b.percentage - a.percentage);
        }
    }

    const winner = details[0] || {};

    const renderList = (items) => {
        if (!items || items.length === 0) return '<li>Đang cập nhật...</li>';
        return items.map(item => `<li>${item}</li>`).join('');
    };

    // Create main content structure
    const mainWrapper = document.querySelector('.result-main-wrapper');
    mainWrapper.innerHTML = `
        <!-- Personality Type Card -->
        <div class="personality-type-card fade-in">
            <div class="personality-header">
                <div class="personality-icon">📚</div>
                <div class="personality-info">
                    <h2>${winner.typeCode} : ${winner.typeName} </h2>
                    <p>${winner.description}</p>
                </div>
            </div>
            <div class="personality-description">
                <h3>📋 Định nghĩa</h3>
                <p>Bạn học hiệu quả nhất qua ${getVARKDescription(winner.typeCode)}. Đây là phong cách học tập tự nhiên và phù hợp nhất với cách bộ não của bạn xử lý thông tin.</p>
            </div>
        </div>

        <!-- Two Columns: Definition & Breakdown -->
        <div class="result-two-columns">
            <div class="definition-section fade-in">
                <h3 class="section-title">
                    <i class="bi bi-info-circle"></i>
                    Mô tả chi tiết
                </h3>
                <div class="section-content">
                    <p>${winner.description || getVARKDetailedDescription(winner.typeCode)}</p>
                    <a href="#" class="learn-more-btn">
                        Xem chi tiết <i class="bi bi-arrow-right"></i>
                    </a>
                </div>
            </div>

            <div class="breakdown-section fade-in" style="animation-delay: 0.1s;">
                <h3 class="section-title">
                    <i class="bi bi-pie-chart"></i>
                    Cấu phần phân loại
                </h3>
                <div class="breakdown-list" id="breakdownList">
                    ${details.map((item, index) => {
        const colors = { 'V': '#4299e1', 'A': '#48bb78', 'R': '#ed8936', 'K': '#f56565' };
        const color = colors[item.typeCode] || '#718096';
        return `
                            <div class="breakdown-item" style="animation-delay: ${0.1 + index * 0.1}s;">
                                <span class="breakdown-label">${item.typeName}</span>
                                <span class="breakdown-value">${item.percentage}%</span>
                                <div class="breakdown-bar">
                                    <div class="breakdown-bar-fill" style="width: ${item.percentage}%; background: ${color};"></div>
                                </div>
                            </div>
                        `;
    }).join('')}
                </div>
            </div>
        </div>

        <!-- Action Cards -->
        <div class="action-cards-section">
            <h3 class="action-cards-title">📊 Nhóm nội dung phần tích</h3>
            <div class="action-cards-grid">
                <div class="action-card fade-in" onclick="scrollToSection('strengths')">
                    <div class="action-card-icon">💪</div>
                    <div class="action-card-content">
                        <h3>Cách học hiệu quả</h3>
                        <p>Phương pháp học phù hợp với bạn</p>
                    </div>
                    <i class="bi bi-chevron-right action-card-arrow"></i>
                </div>
                <div class="action-card fade-in" style="animation-delay: 0.1s;" onclick="scrollToSection('weaknesses')">
                    <div class="action-card-icon">⚠️</div>
                    <div class="action-card-content">
                        <h3>Lưu ý khi học</h3>
                        <p>Những điểm cần chú ý</p>
                    </div>
                    <i class="bi bi-chevron-right action-card-arrow"></i>
                </div>
                <div class="action-card fade-in" style="animation-delay: 0.2s;" onclick="scrollToSection('tools')">
                    <div class="action-card-icon">🛠️</div>
                    <div class="action-card-content">
                        <h3>Công cụ gợi ý</h3>
                        <p>Tools hỗ trợ học tập</p>
                    </div>
                    <i class="bi bi-chevron-right action-card-arrow"></i>
                </div>
                <div class="action-card fade-in" style="animation-delay: 0.3s;" onclick="scrollToSection('advice')">
                    <div class="action-card-icon">💡</div>
                    <div class="action-card-content">
                        <h3>Lời khuyên</h3>
                        <p>Gợi ý phát triển bản thân</p>
                    </div>
                    <i class="bi bi-chevron-right action-card-arrow"></i>
                </div>
            </div>
        </div>

        <!-- Advice Section with Tabs -->
        <div class="advice-section fade-in" id="strengths">
            <div class="advice-header">
                <div class="advice-icon">💡</div>
                <h2>Lời khuyên phát triển</h2>
            </div>
            <div class="advice-tabs">
                <button class="advice-tab active" onclick="switchAdviceTab('learning')">Cách học hiệu quả</button>
                <button class="advice-tab" onclick="switchAdviceTab('tools')">Công cụ gợi ý</button>
                <button class="advice-tab" onclick="switchAdviceTab('tips')">Tips & Tricks</button>
            </div>
            <div class="advice-content" id="adviceContent">
                <h3>🎯 Phương pháp học tập phù hợp</h3>
                <ul>
                    ${renderList(winner.strengths)}
                </ul>
            </div>
        </div>

        <!-- Achievements Section -->
        <div class="achievements-section fade-in">
            <div class="achievements-header">
                <h2>✨ Những gì bạn đã làm được</h2>
                <p>Những thành tựu đáng ghi nhận trong quá trình làm bài</p>
            </div>
            <div class="achievements-grid">
                <div class="achievement-item fade-in">
                    <div class="achievement-icon success">✅</div>
                    <div class="achievement-content">
                        <h3>Hoàn thành bài test</h3>
                        <p>Đã trả lời ${data.answeredQuestions}/${data.totalQuestions} câu hỏi</p>
                    </div>
                </div>
                <div class="achievement-item fade-in" style="animation-delay: 0.1s;">
                    <div class="achievement-icon info">🎯</div>
                    <div class="achievement-content">
                        <h3>Tìm ra phong cách học</h3>
                        <p>Xác định được ${winner.typeName}</p>
                    </div>
                </div>
                <div class="achievement-item fade-in" style="animation-delay: 0.2s;">
                    <div class="achievement-icon warning">⏱️</div>
                    <div class="achievement-content">
                        <h3>Hoàn thành nhanh chóng</h3>
                        <p>Chỉ mất ${Math.floor(data.timeSpent / 60)} phút</p>
                    </div>
                </div>
            </div>
        </div>

        <!-- Result Details Cards -->
        <div class="result-details-section" id="weaknesses">
            <div class="result-details-grid">
                <div class="detail-card fade-in">
                    <div class="detail-card-header">
                        <div class="detail-card-icon">💪</div>
                        <h3 class="detail-card-title">Cách học hiệu quả</h3>
                    </div>
                    <ul class="detail-card-list">
                       ${renderList(winner.strengths)}
                    </ul>
                </div>
                <div class="detail-card fade-in" style="animation-delay: 0.1s;">
                    <div class="detail-card-header">
                        <div class="detail-card-icon">⚠️</div>
                        <h3 class="detail-card-title">Lưu ý khi học</h3>
                    </div>
                    <ul class="detail-card-list" id="tools">
                        ${renderList(winner.weaknesses)}
                    </ul>
                </div>
                <div class="detail-card fade-in" style="animation-delay: 0.2s;">
                    <div class="detail-card-header">
                        <div class="detail-card-icon">🛠️</div>
                        <h3 class="detail-card-title">Công cụ gợi ý</h3>
                    </div>
                    <ul class="detail-card-list">
                        ${renderList(winner.tools)}
                    </ul>
                </div>
                <div class="detail-card fade-in" style="animation-delay: 0.3s;" id="advice">
                    <div class="detail-card-header">
                        <div class="detail-card-icon">💡</div>
                        <h3 class="detail-card-title">Lời khuyên</h3>
                    </div>
                    <ul class="detail-card-list">
                        ${renderList(winner.methods)}
                    </ul>
                </div>
            </div>
        </div>

        <!-- AI Insights -->
        <div class="ai-insights-card fade-in">
            <div class="ai-insights-header">
                <div class="ai-badge">
                    <i class="bi bi-stars"></i>
                    AI Analysis
                </div>
                <h3 class="ai-insights-title">Phân tích thông minh</h3>
            </div>
            <div class="ai-insights-content" id="aiContent">
                <p style="color: var(--text-muted); text-align: center; padding: 1.5rem 0;">
                    Nhấn nút bên dưới để nhận phân tích chi tiết từ AI về phong cách học tập của bạn
                </p>
            </div>
            <button class="generate-ai-btn" id="generateAIBtn" onclick="generateAIAnalysis()">
                <i class="bi bi-sparkles"></i>
                Tạo phân tích AI
            </button>
        </div>

        <!-- Footer Actions -->
        <div class="footer-actions fade-in">
            <h3>Tiếp theo, bạn muốn làm gì?</h3>
            <p>Lưu kết quả hoặc thử các bài test khác để khám phá thêm về bản thân</p>
            <div class="action-buttons">
                <button class="action-btn" onclick="downloadResult()">
                    <i class="bi bi-download"></i>
                    Tải xuống PDF
                </button>
                <button class="action-btn" onclick="shareResult()">
                    <i class="bi bi-share"></i>
                    Chia sẻ
                </button>
                <button class="action-btn" onclick="retakeTest()">
                    <i class="bi bi-arrow-clockwise"></i>
                    Làm lại
                </button>
                <button class="action-btn primary" onclick="window.location.href='/'">
                    <i class="bi bi-house"></i>
                    Về trang chủ
                </button>
            </div>  
        </div>
    `;
}

// ===== MBTI RESULT DISPLAY =====
function displayMBTIResult(data) {
    const pType = data.personalityType || {};

    const mainWrapper = document.querySelector('.result-main-wrapper');
    mainWrapper.innerHTML = `
        <!-- Similar structure for MBTI -->
        <div class="personality-type-card fade-in">
            <div class="personality-header">
                <div class="personality-icon">🎭</div>
                <div class="personality-info">
                    <h2>${pType.typeCode} - ${pType.typeName}</h2>
                    <p>${pType.typeNickname || 'Tính cách của bạn'}</p>
                </div>
            </div>
            <div class="personality-description">
                <h3>📋 Mô tả</h3>
                <p>${pType.description || 'Khám phá tính cách độc đáo của bạn'}</p>
            </div>
        </div>

        <!-- Rest of MBTI content similar to VARK -->
        ${createResultDetailsSection([
        { icon: '💪', title: 'Điểm mạnh', items: parseJSONArray(pType.strengths) },
        { icon: '⚠️', title: 'Điểm yếu', items: parseJSONArray(pType.weaknesses) },
        { icon: '💼', title: 'Nghề nghiệp', items: parseJSONArray(pType.careerPaths) },
        { icon: '🌟', title: 'Người nổi tiếng', items: parseJSONArray(pType.famousPersons) }
    ])}

        ${createAIInsightsSection()}
        ${createFooterActions()}
    `;
}

// ===== HELPER FUNCTIONS FOR HTML GENERATION =====
function createResultDetailsSection(cards) {
    return `
        <div class="result-details-section">
            <div class="result-details-grid">
                ${cards.map((card, index) => `
                    <div class="detail-card fade-in" style="animation-delay: ${index * 0.1}s;">
                        <div class="detail-card-header">
                            <div class="detail-card-icon">${card.icon}</div>
                            <h3 class="detail-card-title">${card.title}</h3>
                        </div>
                        <ul class="detail-card-list">
                            ${card.items.length > 0
            ? card.items.map(item => `<li>${item}</li>`).join('')
            : '<li style="color: var(--text-muted);">Không có dữ liệu</li>'}
                        </ul>
                    </div>
                `).join('')}
            </div>
        </div>
    `;
}

function createAIInsightsSection() {
    return `
        <div class="ai-insights-card fade-in">
            <div class="ai-insights-header">
                <div class="ai-badge">
                    <i class="bi bi-stars"></i>
                    AI Analysis
                </div>
                <h3 class="ai-insights-title">Phân tích thông minh</h3>
            </div>
            <div class="ai-insights-content" id="aiContent">
                <p style="color: var(--text-muted); text-align: center; padding: 1.5rem 0;">
                    Nhấn nút bên dưới để nhận phân tích chi tiết từ AI
                </p>
            </div>
            <button class="generate-ai-btn" id="generateAIBtn" onclick="generateAIAnalysis()">
                <i class="bi bi-sparkles"></i>
                Tạo phân tích AI
            </button>
        </div>
    `;
}

function createFooterActions() {
    return `
        <div class="footer-actions fade-in">
            <h3>Tiếp theo, bạn muốn làm gì?</h3>
            <p>Lưu kết quả hoặc khám phá thêm về bản thân</p>
            <div class="action-buttons">
                <button class="action-btn" onclick="downloadResult()">
                    <i class="bi bi-download"></i>
                    Tải xuống PDF
                </button>
                <button class="action-btn" onclick="shareResult()">
                    <i class="bi bi-share"></i>
                    Chia sẻ
                </button>
                <button class="action-btn" onclick="retakeTest()">
                    <i class="bi bi-arrow-clockwise"></i>
                    Làm lại
                </button>
                <button class="action-btn primary" onclick="window.location.href='/'">
                    <i class="bi bi-house"></i>
                    Về trang chủ
                </button>
            </div>
        </div>
    `;
}

// ===== IQ & EQ RESULTS =====
function displayIQResult(data) {
    // Similar structure...
    console.log('Displaying IQ result:', data);
}

function displayEQResult(data) {
    // Similar structure...
    console.log('Displaying EQ result:', data);
}

function displayGeneralResult(data) {
    // Similar structure...
    console.log('Displaying general result:', data);
}

// ===== AI ANALYSIS =====
async function generateAIAnalysis() {
    const aiContent = document.getElementById('aiContent');
    const generateBtn = document.getElementById('generateAIBtn');

    // Kiểm tra session ID
    if (!sessionId) {
        alert('Không tìm thấy phiên làm việc');
        return;
    }

    // UI Loading
    generateBtn.disabled = true;
    generateBtn.innerHTML = '<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Đang suy nghĩ...';

    aiContent.innerHTML = `
        <div class="ai-loading-container">
            <div class="ai-loader"></div>
            <p class="loading-text">AI đang phân tích kết quả của bạn...</p>
        </div>
    `;

    try {
        // [QUAN TRỌNG] Gọi về Backend của chính mình
        const response = await fetch('/Result/GetAIAnalysis', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                // Thêm RequestVerificationToken nếu dùng AntiForgeryToken trong ASP.NET
            },
            body: JSON.stringify({ sessionId: sessionId })
        });

        if (!response.ok) throw new Error('Network response was not ok');

        const result = await response.json();

        if (result.success) {
            // Hiển thị kết quả (Hỗ trợ định dạng Markdown cơ bản xuống dòng)
            const formattedText = parseMarkdownSimple(result.data);

            aiContent.innerHTML = `
                <div class="ai-response fade-in">
                    <div class="ai-response-header">
                        <i class="bi bi-robot"></i> Đánh giá từ chuyên gia AI
                    </div>
                    <div class="ai-response-body">
                        ${formattedText}
                    </div>
                </div>
            `;
            generateBtn.textContent = '🔄 Phân tích lại';
        } else {
            throw new Error(result.message);
        }

    } catch (error) {
        console.error('Error:', error);
        aiContent.innerHTML = `
            <div class="error-message">
                <i class="bi bi-exclamation-triangle"></i>
                <p>Không thể tạo phân tích lúc này. ${error.message}</p>
            </div>
        `;
        generateBtn.textContent = 'Thử lại';
    } finally {
        generateBtn.disabled = false;
    }
}

// Hàm hỗ trợ format text đơn giản (AI thường trả về Markdown)
function parseMarkdownSimple(text) {
    if (!text) return '';
    let html = text
        // Bold (**text**)
        .replace(/\*\*(.*?)\*\*/g, '<strong>$1</strong>')
        // Bullet points (- text)
        .replace(/^- (.*)/gm, '<li>$1</li>')
        // Heading (### text)
        .replace(/^### (.*)/gm, '<h3>$1</h3>')
        .replace(/^## (.*)/gm, '<h2>$1</h2>')
        // New lines
        .replace(/\n/g, '<br>');

    return html;
}

// ===== UTILITY FUNCTIONS =====
function switchAdviceTab(tab) {
    const tabs = document.querySelectorAll('.advice-tab');
    tabs.forEach(t => t.classList.remove('active'));
    event.target.classList.add('active');

    const content = document.getElementById('adviceContent');
    const winner = currentResultData?.detailedResults?.[0] || {};

    switch (tab) {
        case 'learning':
            content.innerHTML = `
                <h3>🎯 Phương pháp học tập phù hợp</h3>
                <ul>${getVARKLearningTips(winner.typeCode).map(tip => `<li>${tip}</li>`).join('')}</ul>
            `;
            break;
        case 'tools':
            content.innerHTML = `
                <h3>🛠️ Công cụ hỗ trợ học tập</h3>
                <ul>${getVARKTools(winner.typeCode).map(tool => `<li>${tool}</li>`).join('')}</ul>
            `;
            break;
        case 'tips':
            content.innerHTML = `
                <h3>💡 Tips & Tricks</h3>
                <ul>${getVARKAdvice(winner.typeCode).map(advice => `<li>${advice}</li>`).join('')}</ul>
            `;
            break;
    }
}

function scrollToSection(sectionId) {
    const section = document.getElementById(sectionId);
    if (section) {
        section.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
}

function downloadResult() {
    alert('Tính năng đang phát triển!');
}

function retakeTest() {
    if (confirm('Bạn có chắc muốn làm lại?')) {
        window.location.href = `/Test/Detail?testId=${testId}`;
    }
}

function shareResult() {
    const url = window.location.href;
    if (navigator.share) {
        navigator.share({ title: 'Kết quả test', url: url });
    } else {
        navigator.clipboard.writeText(url);
        alert('Đã copy link!');
    }
}

function getVARKDescription(code) {
    const desc = {
        'V': 'hình ảnh, sơ đồ và biểu đồ',
        'A': 'nghe giảng, thảo luận và podcast',
        'R': 'đọc sách, viết ghi chú và tài liệu',
        'K': 'thực hành và trải nghiệm thực tế'
    };
    return desc[code] || 'các phương pháp học tập đa dạng';
}

function getVARKDetailedDescription(code) {
    const desc = {
        'V': 'Người học Visual thường ghi nhớ thông tin tốt nhất thông qua hình ảnh, biểu đồ, sơ đồ tư duy và các yếu tố trực quan khác. Họ thích sử dụng màu sắc, ký hiệu và hình vẽ để tổ chức thông tin.',
        'A': 'Người học Aural tiếp thu thông tin hiệu quả nhất qua âm thanh. Họ thích nghe giảng, tham gia thảo luận nhóm, và học qua podcast hoặc audio books.',
        'R': 'Người học Read/Write ưa thích văn bản và ghi chú. Họ học tốt qua việc đọc sách, viết tóm tắt, làm bài tập và tương tác với tài liệu văn bản.',
        'K': 'Người học Kinesthetic cần trải nghiệm thực tế và thực hành. Họ học tốt nhất qua việc làm, thí nghiệm, và các hoạt động vận động.'
    };
    return desc[code] || '';
}

function getVARKLearningTips(code) {
    const tips = {
        'V': ['Sử dụng mind maps', 'Xem video giảng dạy', 'Vẽ hình minh họa', 'Dùng màu sắc highlight'],
        'A': ['Nghe audio books', 'Tham gia thảo luận', 'Đọc to nội dung', 'Ghi âm bài giảng'],
        'R': ['Viết tóm tắt', 'Đọc sách tài liệu', 'Làm bài tập viết', 'Tạo checklist'],
        'K': ['Thực hành thực tế', 'Làm thí nghiệm', 'Học qua hoạt động', 'Break time vận động']
    };
    return tips[code] || [];
}

function getVARKWeaknesses(code) {
    const weak = {
        'V': ['Khó tiếp thu qua nghe', 'Cần nhiều hình ảnh', 'Dễ mất tập trung không có visual'],
        'A': ['Khó nhớ khi chỉ đọc', 'Cần môi trường yên tĩnh', 'Dễ phân tâm bởi âm thanh'],
        'R': ['Khó tiếp thu qua thuyết trình', 'Cần thời gian đọc', 'Ít hiệu quả với video'],
        'K': ['Khó ngồi yên lâu', 'Cần thực hành', 'Học chậm nếu chỉ lý thuyết']
    };
    return weak[code] || [];
}

function getVARKTools(code) {
    const tools = {
        'V': ['Mind mapping (MindMeister)', 'Flashcards (Quizlet)', 'Video tutorials', 'Infographics'],
        'A': ['Podcasts', 'Recording lectures', 'Text-to-speech', 'Study groups'],
        'R': ['Note-taking (Notion)', 'E-books', 'Summarization tools', 'Writing exercises'],
        'K': ['Lab experiments', 'Project-based learning', 'Simulations', 'Workshops']
    };
    return tools[code] || [];
}

function getVARKAdvice(code) {
    const advice = {
        'V': ['Tạo sơ đồ cho mỗi chủ đề', 'Dùng màu phân loại', 'Xem video trước đọc', 'Vẽ diagrams'],
        'A': ['Đọc to nội dung', 'Tham gia discussions', 'Record và nghe lại', 'Giải thích cho người khác'],
        'R': ['Viết tóm tắt sau bài học', 'Tạo glossary', 'Đọc nhiều tài liệu', 'Làm bài viết'],
        'K': ['Thực hành ngay', 'Tham gia labs', 'Học qua dự án', 'Take breaks']
    };
    return advice[code] || [];
}

// ===== INITIALIZE =====
document.addEventListener('DOMContentLoaded', async () => {
    console.log('🚀 Hybrid Result Page Loaded');

    if (window.resultData) {
        sessionId = window.resultData.sessionId;
        testId = window.resultData.testId;
    }

    if (!sessionId) {
        const urlParams = new URLSearchParams(window.location.search);
        sessionId = urlParams.get('sessionId');
    }

    if (sessionId) {
        await loadResult(sessionId);
    } else {
        showError('Không tìm thấy kết quả test');
    }
});