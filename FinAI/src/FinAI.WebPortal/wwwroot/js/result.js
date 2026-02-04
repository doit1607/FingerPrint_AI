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
        titleElement.textContent = data.testName;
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
        case 'HOLLAND':
        case 'CAREER':
        case 'RIASEC':
            displayHollandResult(data);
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

    if (data.aiReport) {
        console.log("✅ Tìm thấy phân tích AI đã lưu:", data.aiReport);
        const aiText = data.aiReport.executiveSummary || data.aiReport.fullAiResponse;

        if (aiText) {
            setTimeout(() => {
                renderSavedAIAnalysis(aiText);
            }, 0);
        }
    }
}

function renderSavedAIAnalysis(aiText) {
    const aiContent = document.getElementById('aiContent');
    const generateBtn = document.getElementById('generateAIBtn');

    if (aiContent && aiText) {
        const formattedText = parseMarkdownSimple(aiText);

        aiContent.innerHTML = `
            <div class="ai-response fade-in">
                <div class="ai-response-header">
                    <i class="bi bi-robot"></i> Đánh giá từ chuyên gia AI (Đã lưu)
                </div>
                <div class="ai-response-body">
                    ${formattedText}
                </div>
            </div>
        `;

        if (generateBtn) {
            generateBtn.style.display = 'none';

        }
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

    // Hàm render list an toàn (tránh lỗi null)
    const renderList = (items) => {
        if (!items || !Array.isArray(items) || items.length === 0) {
            return '<li style="color: var(--text-muted); list-style: none;">Đang cập nhật dữ liệu...</li>';
        }
        return items.map(item => `<li>${item}</li>`).join('');
    };

    const mainWrapper = document.querySelector('.result-main-wrapper');

    // [QUAN TRỌNG] Đã sửa đoạn gọi getVARKDescription thành winner.description
    mainWrapper.innerHTML = `
        <div class="personality-type-card fade-in">
            <div class="personality-header">
                <div class="personality-icon">📚</div>
                <div class="personality-info">
                    <h2>${winner.typeCode} : ${winner.typeName}</h2>
                    <p>Phong cách học tập chủ đạo của bạn</p>
                </div>
            </div>
            <div class="personality-description">
                <h3>📋 Tổng quan</h3>
                <p>${winner.description || 'Đang cập nhật mô tả...'}</p>
            </div>
        </div>

        <div class="result-two-columns">
            <div class="definition-section fade-in">
                <h3 class="section-title">
                    <i class="bi bi-info-circle"></i>
                    Chi tiết phong cách
                </h3>
                <div class="section-content">
                    <p>${winner.description || 'Chưa có mô tả chi tiết.'}</p>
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

        <div class="action-cards-section">
            <h3 class="action-cards-title">📊 Nhóm nội dung phân tích</h3>
            <div class="action-cards-grid">
                <div class="action-card fade-in" onclick="scrollToSection('strengths')">
                    <div class="action-card-icon">💪</div>
                    <div class="action-card-content">
                        <h3>Cách học hiệu quả</h3>
                        <p>Phương pháp tối ưu</p>
                    </div>
                    <i class="bi bi-chevron-right action-card-arrow"></i>
                </div>
                </div>
        </div>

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

        <div class="achievements-section fade-in">
             <div class="achievements-header">
                <h2>✨ Những gì bạn đã làm được</h2>
                <p>Những thành tựu đáng ghi nhận</p>
            </div>
            </div>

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

        ${createAIInsightsSection()}
        ${createFooterActions()}
    `;
}

// ===== HOLLAND (RIASEC) RESULT DISPLAY =====
function displayHollandResult(data) {
    let details = data.detailedResults || [];
    const dimensions = data.dimensionScores || {};
    const hollandCode = data.resultTypeCode || '';

    // Nếu không có detailedResults, tạo từ dimensionScores
    if (details.length === 0 && Object.keys(dimensions).length > 0) {
        const hollandTypes = {
            'R': { name: 'Realistic (Thực tế)', icon: '🔧', description: 'Thích làm việc với đồ vật, máy móc, công cụ' },
            'I': { name: 'Investigative (Nghiên cứu)', icon: '🔬', description: 'Thích quan sát, học hỏi, phân tích, giải quyết vấn đề' },
            'A': { name: 'Artistic (Nghệ thuật)', icon: '🎨', description: 'Thích sáng tạo, thể hiện bản thân qua nghệ thuật' },
            'S': { name: 'Social (Xã hội)', icon: '👥', description: 'Thích làm việc với người, giúp đỡ, dạy dỗ, chăm sóc' },
            'E': { name: 'Enterprising (Doanh nghiệp)', icon: '💼', description: 'Thích lãnh đạo, thuyết phục, quản lý' },
            'C': { name: 'Conventional (Truyền thống)', icon: '📋', description: 'Thích làm việc với dữ liệu, tổ chức, hệ thống' }
        };

        const totalScore = Object.values(dimensions).reduce((sum, val) => sum + (val || 0), 0);
        
        if (totalScore > 0) {
            details = Object.keys(dimensions).map(code => ({
                typeCode: code,
                typeName: hollandTypes[code]?.name || code,
                icon: hollandTypes[code]?.icon || '📌',
                description: hollandTypes[code]?.description || '',
                score: dimensions[code] || 0,
                percentage: Math.round(((dimensions[code] || 0) / totalScore) * 100)
            }));
            details.sort((a, b) => b.percentage - a.percentage);
        }
    }

    const top3 = details.slice(0, 3);
    const winner = details[0] || {};

    const renderList = (items) => {
        if (!items || !Array.isArray(items) || items.length === 0) {
            return '<li style="color: var(--text-muted); list-style: none;">Đang cập nhật dữ liệu...</li>';
        }
        return items.map(item => `<li>${item}</li>`).join('');
    };

    const mainWrapper = document.querySelector('.result-main-wrapper');

    mainWrapper.innerHTML = `
        <div class="personality-type-card fade-in">
            <div class="personality-header">
                <div class="personality-icon">${winner.icon || '🎯'}</div>
                <div class="personality-info">
                    <h2>Mã Holland: ${hollandCode}</h2>
                    <p>Định hướng nghề nghiệp của bạn</p>
                </div>
            </div>
            <div class="personality-description">
                <h3>📋 Tổng quan</h3>
                <p>${data.resultSummary || winner.description || 'Mã Holland của bạn cho thấy xu hướng nghề nghiệp phù hợp nhất với tính cách và sở thích của bạn.'}</p>
            </div>
        </div>

        <div class="result-two-columns">
            <div class="definition-section fade-in">
                <h3 class="section-title">
                    <i class="bi bi-trophy"></i>
                    Top 3 Nhóm Nghề Nghiệp
                </h3>
                <div class="section-content">
                    ${top3.map((item, index) => `
                        <div class="holland-top-item" style="margin-bottom: 1rem; padding: 1rem; background: var(--bg-secondary); border-radius: 8px;">
                            <div style="display: flex; align-items: center; gap: 0.75rem; margin-bottom: 0.5rem;">
                                <span style="font-size: 2rem;">${item.icon}</span>
                                <div>
                                    <strong style="font-size: 1.1rem; color: var(--primary);">#${index + 1} ${item.typeCode} - ${item.typeName}</strong>
                                    <div style="color: var(--text-secondary); font-size: 0.9rem;">${item.percentage}% phù hợp</div>
                                </div>
                            </div>
                            <p style="margin: 0; color: var(--text-primary);">${item.description}</p>
                        </div>
                    `).join('')}
                </div>
            </div>

            <div class="breakdown-section fade-in" style="animation-delay: 0.1s;">
                <h3 class="section-title">
                    <i class="bi bi-pie-chart"></i>
                    Phân tích RIASEC
                </h3>
                <div class="breakdown-list" id="breakdownList">
                    ${details.map((item, index) => {
                        const colors = { 
                            'R': '#8b5cf6', 
                            'I': '#3b82f6', 
                            'A': '#ec4899', 
                            'S': '#10b981', 
                            'E': '#f59e0b', 
                            'C': '#6366f1' 
                        };
                        const color = colors[item.typeCode] || '#718096';
                        return `
                            <div class="breakdown-item" style="animation-delay: ${0.1 + index * 0.1}s;">
                                <span class="breakdown-label">${item.icon} ${item.typeName}</span>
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

        <div class="action-cards-section">
            <h3 class="action-cards-title">💼 Gợi ý nghề nghiệp</h3>
            <div class="action-cards-grid">
                <div class="action-card fade-in" onclick="scrollToSection('careers')">
                    <div class="action-card-icon">🎯</div>
                    <div class="action-card-content">
                        <h3>Nghề nghiệp phù hợp</h3>
                        <p>Danh sách gợi ý</p>
                    </div>
                    <i class="bi bi-chevron-right action-card-arrow"></i>
                </div>
                <div class="action-card fade-in" style="animation-delay: 0.1s;" onclick="scrollToSection('strengths')">
                    <div class="action-card-icon">💪</div>
                    <div class="action-card-content">
                        <h3>Điểm mạnh</h3>
                        <p>Khả năng nổi bật</p>
                    </div>
                    <i class="bi bi-chevron-right action-card-arrow"></i>
                </div>
                <div class="action-card fade-in" style="animation-delay: 0.2s;" onclick="scrollToSection('advice')">
                    <div class="action-card-icon">💡</div>
                    <div class="action-card-content">
                        <h3>Lời khuyên</h3>
                        <p>Phát triển sự nghiệp</p>
                    </div>
                    <i class="bi bi-chevron-right action-card-arrow"></i>
                </div>
            </div>
        </div>

        <div class="result-details-section" id="careers">
            <div class="result-details-grid">
                <div class="detail-card fade-in">
                    <div class="detail-card-header">
                        <div class="detail-card-icon">🎯</div>
                        <h3 class="detail-card-title">Nghề nghiệp phù hợp</h3>
                    </div>
                    <ul class="detail-card-list">
                        ${renderList(winner.careerPaths || winner.careers)}
                    </ul>
                </div>
                <div class="detail-card fade-in" style="animation-delay: 0.1s;" id="strengths">
                    <div class="detail-card-header">
                        <div class="detail-card-icon">💪</div>
                        <h3 class="detail-card-title">Điểm mạnh</h3>
                    </div>
                    <ul class="detail-card-list">
                        ${renderList(winner.strengths)}
                    </ul>
                </div>
                <div class="detail-card fade-in" style="animation-delay: 0.2s;">
                    <div class="detail-card-header">
                        <div class="detail-card-icon">📚</div>
                        <h3 class="detail-card-title">Môi trường làm việc</h3>
                    </div>
                    <ul class="detail-card-list">
                        ${renderList(winner.environment || winner.workEnvironment)}
                    </ul>
                </div>
                <div class="detail-card fade-in" style="animation-delay: 0.3s;" id="advice">
                    <div class="detail-card-header">
                        <div class="detail-card-icon">💡</div>
                        <h3 class="detail-card-title">Lời khuyên phát triển</h3>
                    </div>
                    <ul class="detail-card-list">
                        ${renderList(winner.developmentAdvice || winner.advice)}
                    </ul>
                </div>
            </div>
        </div>

        ${createAIInsightsSection()}

        <div class="action-buttons-section fade-in">
            <button class="action-btn secondary" onclick="downloadResult()">
                <i class="bi bi-download"></i>
                Tải báo cáo
            </button>
            <button class="action-btn secondary" onclick="shareResult()">
                <i class="bi bi-share"></i>
                Chia sẻ
            </button>
            <button class="action-btn primary" onclick="retakeTest()">
                <i class="bi bi-arrow-repeat"></i>
                Làm lại
            </button>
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
    // Kiểm tra subscription status từ currentResultData
    const hasSubscription = currentResultData?.hasActiveSubscription ?? false;
    const isAuthenticated = currentResultData?.isAuthenticated ?? false;
    const hasAIReport = currentResultData?.aiReport != null;

    // Nếu đã có AI report, hiển thị luôn
    if (hasAIReport) {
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
                        Đang tải phân tích AI...
                    </p>
                </div>
            </div>
        `;
    }

    // Nếu chưa đăng nhập
    if (!isAuthenticated) {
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
                    <div class="subscription-required">
                        <div class="subscription-icon">🔐</div>
                        <h3>Yêu cầu đăng nhập</h3>
                        <p>Vui lòng đăng nhập để sử dụng tính năng Phân tích AI</p>
                        <button class="action-btn primary" onclick="window.location.href='/Authentication/Login'">
                            <i class="bi bi-box-arrow-in-right"></i>
                            Đăng nhập ngay
                        </button>
                    </div>
                </div>
            </div>
        `;
    }

    // Nếu chưa có subscription
    if (!hasSubscription) {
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
                    <div class="subscription-required">
                        <div class="subscription-icon">🔒</div>
                        <h3>Tính năng Premium</h3>
                        <p>Bạn cần đăng ký gói dịch vụ để sử dụng tính năng Phân tích AI</p>
                        <button class="action-btn primary" onclick="window.location.href='/Service'">
                            <i class="bi bi-star-fill"></i>
                            Đăng ký gói dịch vụ
                        </button>
                    </div>
                </div>
            </div>
        `;
    }

    // Có subscription, hiển thị nút generate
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
            // Kiểm tra nếu cần đăng ký dịch vụ
            if (result.requireSubscription) {
                aiContent.innerHTML = `
                    <div class="subscription-required">
                        <div class="subscription-icon">🔒</div>
                        <h3>Tính năng Premium</h3>
                        <p>${result.message}</p>
                        <button class="action-btn primary" onclick="window.location.href='/Service'">
                            <i class="bi bi-star-fill"></i>
                            Đăng ký gói dịch vụ
                        </button>
                    </div>
                `;
                // Ẩn nút generate
                if (generateBtn) {
                    generateBtn.style.display = 'none';
                }
                return;
            }
            
            // Kiểm tra nếu cần đăng nhập
            if (result.requireLogin) {
                aiContent.innerHTML = `
                    <div class="subscription-required">
                        <div class="subscription-icon">🔐</div>
                        <h3>Yêu cầu đăng nhập</h3>
                        <p>${result.message}</p>
                        <button class="action-btn primary" onclick="window.location.href='/Authentication/Login'">
                            <i class="bi bi-box-arrow-in-right"></i>
                            Đăng nhập ngay
                        </button>
                    </div>
                `;
                // Ẩn nút generate
                if (generateBtn) {
                    generateBtn.style.display = 'none';
                }
                return;
            }
            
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

    const renderList = (items) => {
        if (!items || !Array.isArray(items) || items.length === 0) {
            return '<li style="color: var(--text-muted); list-style: none;">Đang cập nhật dữ liệu...</li>';
        }
        return items.map(item => `<li>${item}</li>`).join('');
    };

    switch (tab) {
        case 'learning':
            content.innerHTML = `
                <h3>🎯 Phương pháp học tập phù hợp</h3>
                <ul>
                    ${renderList(winner.strengths)}
                </ul>
            `;
            break;
        case 'tools':
            content.innerHTML = `
                <h3>🛠️ Công cụ hỗ trợ học tập</h3>
                <ul>
                    ${renderList(winner.tools)}
                </ul>
            `;
            break;
        case 'tips':
            content.innerHTML = `
                <h3>💡 Tips & Tricks</h3>
                <ul>
                    ${renderList(winner.methods)}
                </ul>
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