// ===== MBTI Test - Load data from API =====
let questions = [];
let types = {};
let varkStyles = {}; // Store VARK styles from database

// Test State
let currentQuestion = 0;
let answers = {};
let scores = { E: 0, I: 0, S: 0, N: 0, T: 0, F: 0, J: 0, P: 0 };
let startTime = null;
let timerInterval = null;
let sessionId = null;
let testId = null;
let resultChart = null; // Global chart instance

// ===== HELPER FUNCTIONS =====
function parseJSONArray(input) {
    if (!input) return [];


    if (Array.isArray(input)) {
        return input;
    }

    if (typeof input === 'string') {
        const trimmed = input.trim();

        try {
            return JSON.parse(trimmed);
        } catch (error) {
            
            if (trimmed.startsWith('[') && trimmed.endsWith(']')) {
                try {
                    // Replace dấu ' thành " (Lưu ý: Chỉ là giải pháp tình thế)
                    const fixedJson = trimmed.replace(/'/g, '"');
                    return JSON.parse(fixedJson);
                } catch (e2) {
                    console.warn('Không thể sửa lỗi JSON, trả về mảng rỗng:', input);
                }
            }
        }
    }

    // Nếu mọi cách đều thất bại, trả về mảng rỗng để không crash web
    return [];
}

function getDimensionFromType(questionType) {
    const typeMap = {
        'Extraversion': 'E-I',
        'Introversion': 'E-I',
        'Sensing': 'S-N',
        'Intuition': 'S-N',
        'Thinking': 'T-F',
        'Feeling': 'T-F',
        'Judging': 'J-P',
        'Perceiving': 'J-P'
    };
    return typeMap[questionType] || 'E-I';
}

function showError(message) {
    const container = document.querySelector('.test-container');
    if (container) {
        container.innerHTML = `
            <div style="text-align: center; padding: 3rem; color: #ef4444;">
                <i class="bi bi-exclamation-triangle" style="font-size: 3rem; margin-bottom: 1rem;"></i>
                <h3>${message}</h3>
                <button onclick="window.location.reload()" 
                        style="margin-top: 1rem; padding: 0.5rem 1rem; 
                               background: #3b82f6; color: white; border: none; 
                               border-radius: 0.5rem; cursor: pointer;">
                    Thử lại
                </button>
            </div>
        `;
    }
}

function getTestIdFromUrl() {
    const urlParams = new URLSearchParams(window.location.search);
    const id = urlParams.get('testId');

    console.log('URL:', window.location.href);
    console.log('TestId from URL:', id);

    if (!id || id.trim() === '') {
        console.error('Invalid testId:', id);
        return null;
    }

    return id;
}

async function loadQuestionsFromAPI(testIdParam) {
    if (!testIdParam) {
        console.error('Invalid testId provided:', testIdParam);
        showError('TestId không hợp lệ');
        return false;
    }

    try {
        console.log(`Loading questions for testId: ${testIdParam}`);

        const response = await fetch(`/Test/GetQuestions?testId=${testIdParam}`);

        if (!response.ok) {
            throw new Error(`HTTP ${response.status}: ${response.statusText}`);
        }

        const result = await response.json();
        console.log('API Response:', result);

        if (result.success && result.data && result.data.length > 0) {
            questions = result.data.map(q => ({
                id: q.questionId,
                text: q.questionText,
                dimension: q.scoreDimension || getDimensionFromType(q.questionType),
                category: q.questionCategory,
                answers: q.options.map(opt => opt.optionText),
                options: q.options,
                type: q.questionType,
                displayOrder: q.displayOrder
            }));

            console.log(`✅ Loaded ${questions.length} questions into array`);
            return true;
        } else {
            console.warn('No questions found:', result.message);
            showError(result.message || 'Không tìm thấy câu hỏi');
            return false;
        }
    } catch (error) {
        console.error('❌ Failed to load questions:', error);
        showError('Không thể tải câu hỏi. Vui lòng thử lại!');
        return false;
    }
}

// ===== TEST INITIALIZATION =====

async function initTest() {
    console.log('🚀 Initializing test...');

    currentQuestion = 0;
    answers = {};
    scores = { E: 0, I: 0, S: 0, N: 0, T: 0, F: 0, J: 0, P: 0 };

    const resultSection = document.getElementById('resultSection');
    if (resultSection) {
        resultSection.style.display = 'none';
    }

    const testSection = document.getElementById('test');
    if (testSection) {
        testSection.style.display = 'block';
    }

    if (questions.length === 0) {
        testId = getTestIdFromUrl();
        if (!testId) {
            showError('Không tìm thấy Test ID trong URL');
            return;
        }

        const loaded = await loadQuestionsFromAPI(testId);
        if (!loaded) {
            console.error('❌ Failed to load questions');
            return;
        }
    }

    console.log(`✅ Test initialized with ${questions.length} questions`);

    initQuestionsGrid();
    loadQuestion();
    startTimer();
    updateStats();

    const testSectionEl = document.getElementById('test');
    if (testSectionEl) {
        testSectionEl.scrollIntoView({ behavior: 'smooth' });
    }
}

// ===== QUESTION NAVIGATION =====

function initQuestionsGrid() {
    const grid = document.getElementById('questionsGrid');
    if (!grid) return;

    grid.innerHTML = '';

    for (let i = 0; i < questions.length; i++) {
        const dot = document.createElement('div');
        dot.className = 'question-dot';
        dot.textContent = i + 1;
        dot.onclick = () => goToQuestion(i);
        grid.appendChild(dot);
    }

    updateQuestionsGrid();
}

function updateQuestionsGrid() {
    const dots = document.querySelectorAll('.question-dot');

    dots.forEach((dot, index) => {
        dot.classList.remove('current', 'answered');

        if (index === currentQuestion) {
            dot.classList.add('current');
        } else if (answers[index] !== undefined) {
            dot.classList.add('answered');
        }
    });
}

function goToQuestion(index) {
    if (index < 0 || index >= questions.length) {
        console.warn('Invalid question index:', index);
        return;
    }

    currentQuestion = index;
    loadQuestion();
    updateQuestionsGrid();
    updateStats();
}

function loadQuestion() {
    if (questions.length === 0) {
        console.error('No questions loaded');
        return;
    }

    const question = questions[currentQuestion];

    const questionNumberEl = document.getElementById('questionNumber');
    const questionTextEl = document.getElementById('questionText');

    if (questionNumberEl) {
        questionNumberEl.textContent = `Câu hỏi ${currentQuestion + 1}`;
    }

    if (questionTextEl) {
        questionTextEl.textContent = question.text;
    }

    const answersContainer = document.getElementById('answersContainer');
    if (!answersContainer) {
        console.error('Answers container not found');
        return;
    }

    answersContainer.innerHTML = '';

    question.answers.forEach((answer, index) => {
        const answerDiv = document.createElement('div');
        answerDiv.className = 'answer-option';
        if (answers[currentQuestion] === index) {
            answerDiv.classList.add('selected');
        }

        answerDiv.innerHTML = `
            <div class="answer-radio"></div>
            <span>${answer}</span>
        `;

        answerDiv.onclick = () => selectAnswer(index);
        answersContainer.appendChild(answerDiv);
    });

    const progress = ((currentQuestion + 1) / questions.length) * 100;
    const progressFill = document.getElementById('progressFill');
    const progressText = document.getElementById('progressText');

    if (progressFill) {
        progressFill.style.width = `${progress}%`;
    }

    if (progressText) {
        progressText.textContent = `Câu ${currentQuestion + 1} / ${questions.length}`;
    }

    const btnPrev = document.getElementById('btnPrev');
    const btnNext = document.getElementById('btnNext');

    if (btnPrev) {
        btnPrev.disabled = currentQuestion === 0;
    }

    if (btnNext) {
        btnNext.disabled = false;
    }
}

function selectAnswer(answerIndex) {
    answers[currentQuestion] = answerIndex;

    const answerOptions = document.querySelectorAll('.answer-option');
    answerOptions.forEach((option, index) => {
        option.classList.toggle('selected', index === answerIndex);
    });

    updateQuestionsGrid();
    updateStats();
}

function nextQuestion() {
    if (currentQuestion < questions.length - 1) {
        currentQuestion++;
        loadQuestion();
        updateQuestionsGrid();
        updateStats();
    }
}

function previousQuestion() {
    if (currentQuestion > 0) {
        currentQuestion--;
        loadQuestion();
        updateQuestionsGrid();
        updateStats();
    }
}

function updateStats() {
    const answeredCount = Object.keys(answers).length;
    const remainingCount = questions.length - answeredCount;

    const answeredEl = document.getElementById('answeredCount');
    const remainingEl = document.getElementById('remainingCount');

    if (answeredEl) answeredEl.textContent = answeredCount;
    if (remainingEl) remainingEl.textContent = remainingCount;
}

// ===== TIMER FUNCTIONS =====

function startTimer() {
    startTime = new Date();

    timerInterval = setInterval(() => {
        const now = new Date();
        const diff = Math.floor((now - startTime) / 1000);
        const minutes = Math.floor(diff / 60);
        const seconds = diff % 60;

        const timerEl = document.getElementById('timerValue');
        if (timerEl) {
            timerEl.textContent =
                `${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`;
        }
    }, 1000);
}

function stopTimer() {
    if (timerInterval) {
        clearInterval(timerInterval);
        timerInterval = null;
    }
}

function getTimeSpent() {
    if (!startTime) return 0;
    const now = new Date();
    return Math.floor((now - startTime) / 1000);
}

// ===== TEST SUBMISSION =====

async function submitTest() {
    if (questions.length === 0) {
        alert('❌ Không có câu hỏi để submit!');
        return;
    }

    const unanswered = questions.length - Object.keys(answers).length;

    if (unanswered > 0) {
        const confirmSubmit = confirm(
            `⚠️ Bạn còn ${unanswered} câu chưa trả lời.\n\n` +
            `Kết quả có thể không chính xác.\n\n` +
            `Bạn có chắc muốn xem kết quả?`
        );

        if (!confirmSubmit) return;
    }

    stopTimer();

    const realUserId = window.currentUserId ? window.currentUserId : null;

    console.log("👤 Logged in User ID:", realUserId);

    const submissionData = {
        testId: testId || getTestIdFromUrl(),
        userId: realUserId,
        answers: {},
        timeSpent: getTimeSpent()
    };

    Object.keys(answers).forEach(questionIndex => {
        const question = questions[questionIndex];
        const answerIndex = answers[questionIndex];
        const option = question.options[answerIndex];
        submissionData.answers[question.id] = option.optionId;
    });

    console.log('📤 Submitting test:', submissionData);

    try {
        const btnSubmit = document.getElementById('btnSubmit');
        if (btnSubmit) {
            const originalText = btnSubmit.innerHTML;
            btnSubmit.innerHTML = '<i class="bi bi-hourglass-split"></i> Đang xử lý...';
            btnSubmit.disabled = true;

            const response = await fetch('/Test/SubmitTest', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(submissionData)
            });

            const result = await response.json();
            console.log('📥 Server response:', result);

            btnSubmit.innerHTML = originalText;
            btnSubmit.disabled = false;

            if (result.success && result.data) {
                displayResult(result.data);
                sessionId = result.data.sessionId;
            } else {
                alert('❌ ' + (result.message || 'Có lỗi xảy ra khi xử lý kết quả'));
            }
        }
    } catch (error) {
        console.error('❌ Error submitting test:', error);
        alert('❌ Không thể gửi kết quả! Vui lòng thử lại.');

        const btnSubmit = document.getElementById('btnSubmit');
        if (btnSubmit) {
            btnSubmit.innerHTML = '<i class="bi bi-check-circle"></i> Xem kết quả';
            btnSubmit.disabled = false;
        }
    }
}

// ===== DISPLAY RESULTS =====

function displayResult(data) {
    console.log('🎉 Displaying result:', data);

    // Hide test section
    const testSection = document.getElementById('test');
    if (testSection) {
        testSection.style.display = 'none';
    }

    // Show result section
    const resultSection = document.getElementById('resultSection');
    if (!resultSection) {
        console.error('Result section not found');
        return;
    }

    // Determine display method based on category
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

    // Show stats
    displayResultStats(data);

    // Show result section
    resultSection.style.display = 'block';
    resultSection.scrollIntoView({ behavior: 'smooth' });
}

// Display MBTI Result
function displayMBTIResult(data) {
    if (!data.personalityType) {
        displayGeneralResult(data);
        return;
    }

    const resultTypeEl = document.getElementById('resultType');
    const resultDescEl = document.getElementById('resultDescription');

    if (resultTypeEl) {
        resultTypeEl.textContent = `${data.personalityType.typeCode} - ${data.personalityType.typeName}`;
        if (data.personalityType.typeNickname) {
            resultTypeEl.textContent += ` (${data.personalityType.typeNickname})`;
        }
    }

    if (resultDescEl) {
        resultDescEl.textContent = data.personalityType.description || 'Khám phá tính cách độc đáo của bạn';
    }

    // Display MBTI radar chart
    if (data.dimensionScores && Object.keys(data.dimensionScores).length > 0) {
        displayMBTIRadarChart(data.dimensionScores);
    }

    // Fill strengths, weaknesses, careers, famous persons
    fillList('strengths', parseJSONArray(data.personalityType.strengths));
    fillList('weaknesses', parseJSONArray(data.personalityType.weaknesses));
    fillList('careers', parseJSONArray(data.personalityType.careerPaths));
    fillList('workStyle', parseJSONArray(data.personalityType.famousPersons));
}

function displayVARKResult(data) {
    const resultTypeEl = document.getElementById('resultType');
    const resultDescEl = document.getElementById('resultDescription');
    const breakdownContainer = document.getElementById('varkBreakdown'); // Div chứa danh sách %

    // Lấy danh sách chi tiết từ Backend
    const details = data.detailedResults || [];
    const dimensions = data.dimensionScores || {};

    // 1. [MỚI] Hiển thị danh sách % chi tiết (V: 40%, A: 30%...)
    if (breakdownContainer && details.length > 0) {
        breakdownContainer.style.display = 'block';
        breakdownContainer.innerHTML = ''; // Clear cũ

        // Map màu sắc
        const colorMap = { 'V': '#3b82f6', 'A': '#10b981', 'R': '#f59e0b', 'K': '#ef4444' };

        details.forEach(item => {
            const color = colorMap[item.typeCode] || '#6b7280';

            // Render thẻ HTML cho từng dòng
            const html = `
                <div style="background: #fff; padding: 15px; margin-bottom: 15px; border-radius: 8px; box-shadow: 0 2px 5px rgba(0,0,0,0.05); border-left: 5px solid ${color};">
                    <div style="display: flex; justify-content: space-between; margin-bottom: 8px;">
                        <strong style="color: ${color}; font-size: 1.1em;">${item.typeName}</strong>
                        <span style="font-weight: bold;">${item.percentage}%</span>
                    </div>
                    <div style="background: #f3f4f6; height: 8px; border-radius: 4px;">
                        <div style="width: ${item.percentage}%; height: 100%; background: ${color}; border-radius: 4px;"></div>
                    </div>
                    <div style="margin-top: 8px; font-size: 0.9em; color: #666; font-style: italic;">
                        ${item.description || ''}
                    </div>
                </div>
            `;
            breakdownContainer.innerHTML += html;
        });
    }

    // 2. Hiển thị Tiêu đề chính (Winner)
    // Nếu có danh sách chi tiết, lấy thằng đầu tiên (đã sort) làm winner
    // Nếu không, lấy từ data.personalityType (fallback)
    let winnerType = null;

    if (details.length > 0) {
        // Map từ DimensionDetailDto sang cấu trúc hiển thị
        winnerType = {
            typeName: details[0].typeName,
            typeCode: details[0].typeCode,
            description: "Dưới đây là lời khuyên chi tiết cho phong cách chủ đạo của bạn.",
            strengths: details[0].strengths,
            weaknesses: details[0].weaknesses,
            careerPaths: details[0].methods, // Map Methods -> Cột 3
            famousPersons: [] // Cột 4 để trống hoặc map cái khác
        };
        // Update tiêu đề
        if (resultTypeEl) resultTypeEl.textContent = `Phong cách chủ đạo: ${winnerType.typeName}`;
    }
    else if (data.personalityType) {
        winnerType = data.personalityType;
        if (resultTypeEl) resultTypeEl.textContent = `${winnerType.typeName} (${winnerType.typeCode})`;
    }

    // 3. Hiển thị chi tiết 4 thẻ bên dưới (Dành cho Winner)
    if (winnerType) {
        if (resultDescEl) resultDescEl.textContent = winnerType.description;

        // Đổi tiêu đề 4 thẻ
        updateResultCardTitles(
            '🎯 Điểm Mạnh & Đặc Điểm',
            '⚠️ Điểm Yếu Cần Khắc Phục',
            '💡 Phương Pháp Học Tập',
            '📚 Công Cụ Hỗ Trợ'
        );

        fillList('strengths', parseJSONArray(pType.strengths));
        fillList('weaknesses', parseJSONArray(pType.weaknesses));
        fillList('careers', parseJSONArray(pType.careerPaths));
        fillList('workStyle', parseJSONArray(pType.developmentAdvice));
    }
    // 4. Vẽ biểu đồ (nếu có điểm)
    if (Object.keys(dimensions).length > 0) {
        displayVARKChart(dimensions);
    }
}

// Helper đổi tiêu đề thẻ kết quả
function updateResultCardTitles(t1, t2, t3, t4) {
    const ids = ['resultCard1Title', 'resultCard2Title', 'resultCard3Title', 'resultCard4Title'];
    const titles = [t1, t2, t3, t4];
    ids.forEach((id, index) => {
        const el = document.getElementById(id);
        if (el) el.textContent = titles[index];
    });
}

// Helper nhỏ để đổi tiêu đề thẻ
function updateResultCardTitles(t1, t2, t3, t4) {
    const ids = ['resultCard1Title', 'resultCard2Title', 'resultCard3Title', 'resultCard4Title'];
    const titles = [t1, t2, t3, t4];
    ids.forEach((id, index) => {
        const el = document.getElementById(id);
        if (el) el.textContent = titles[index];
    });
}

function getDimensionFromType(questionType) {
    const typeMap = {
        'Extraversion': 'E-I',
        'Introversion': 'E-I',
        'Sensing': 'S-N',
        'Intuition': 'S-N',
        'Thinking': 'T-F',
        'Feeling': 'T-F',
        'Judging': 'J-P',
        'Perceiving': 'J-P'
    };
    return typeMap[questionType] || 'E-I';
}

function showError(message) {
    const container = document.querySelector('.test-container');
    if (container) {
        container.innerHTML = `
            <div style="text-align: center; padding: 3rem; color: #ef4444;">
                <i class="bi bi-exclamation-triangle" style="font-size: 3rem; margin-bottom: 1rem;"></i>
                <h3>${message}</h3>
                <button onclick="window.location.reload()" 
                        style="margin-top: 1rem; padding: 0.5rem 1rem; 
                               background: #3b82f6; color: white; border: none; 
                               border-radius: 0.5rem; cursor: pointer;">
                    Thử lại
                </button>
            </div>
        `;
    }
}

function getTestIdFromUrl() {
    const urlParams = new URLSearchParams(window.location.search);
    const id = urlParams.get('testId');

    console.log('URL:', window.location.href);
    console.log('TestId from URL:', id);

    if (!id || id.trim() === '') {
        console.error('Invalid testId:', id);
        return null;
    }

    return id;
}

async function loadQuestionsFromAPI(testIdParam) {
    if (!testIdParam) {
        console.error('Invalid testId provided:', testIdParam);
        showError('TestId không hợp lệ');
        return false;
    }

    try {
        console.log(`Loading questions for testId: ${testIdParam}`);

        const response = await fetch(`/Test/GetQuestions?testId=${testIdParam}`);

        if (!response.ok) {
            throw new Error(`HTTP ${response.status}: ${response.statusText}`);
        }

        const result = await response.json();
        console.log('API Response:', result);

        if (result.success && result.data && result.data.length > 0) {
            questions = result.data.map(q => ({
                id: q.questionId,
                text: q.questionText,
                dimension: q.scoreDimension || getDimensionFromType(q.questionType),
                category: q.questionCategory,
                answers: q.options.map(opt => opt.optionText),
                options: q.options,
                type: q.questionType,
                displayOrder: q.displayOrder
            }));

            console.log(`✅ Loaded ${questions.length} questions into array`);
            return true;
        } else {
            console.warn('No questions found:', result.message);
            showError(result.message || 'Không tìm thấy câu hỏi');
            return false;
        }
    } catch (error) {
        console.error('❌ Failed to load questions:', error);
        showError('Không thể tải câu hỏi. Vui lòng thử lại!');
        return false;
    }
}

// ===== TEST INITIALIZATION =====

async function initTest() {
    console.log('🚀 Initializing test...');

    currentQuestion = 0;
    answers = {};
    scores = { E: 0, I: 0, S: 0, N: 0, T: 0, F: 0, J: 0, P: 0 };

    const resultSection = document.getElementById('resultSection');
    if (resultSection) {
        resultSection.style.display = 'none';
    }

    const testSection = document.getElementById('test');
    if (testSection) {
        testSection.style.display = 'block';
    }

    if (questions.length === 0) {
        testId = getTestIdFromUrl();
        if (!testId) {
            showError('Không tìm thấy Test ID trong URL');
            return;
        }

        const loaded = await loadQuestionsFromAPI(testId);
        if (!loaded) {
            console.error('❌ Failed to load questions');
            return;
        }
    }

    console.log(`✅ Test initialized with ${questions.length} questions`);

    initQuestionsGrid();
    loadQuestion();
    startTimer();
    updateStats();

    const testSectionEl = document.getElementById('test');
    if (testSectionEl) {
        testSectionEl.scrollIntoView({ behavior: 'smooth' });
    }
}

// ===== QUESTION NAVIGATION =====

function initQuestionsGrid() {
    const grid = document.getElementById('questionsGrid');
    if (!grid) return;

    grid.innerHTML = '';

    for (let i = 0; i < questions.length; i++) {
        const dot = document.createElement('div');
        dot.className = 'question-dot';
        dot.textContent = i + 1;
        dot.onclick = () => goToQuestion(i);
        grid.appendChild(dot);
    }

    updateQuestionsGrid();
}

function updateQuestionsGrid() {
    const dots = document.querySelectorAll('.question-dot');

    dots.forEach((dot, index) => {
        dot.classList.remove('current', 'answered');

        if (index === currentQuestion) {
            dot.classList.add('current');
        } else if (answers[index] !== undefined) {
            dot.classList.add('answered');
        }
    });
}

function goToQuestion(index) {
    if (index < 0 || index >= questions.length) {
        console.warn('Invalid question index:', index);
        return;
    }

    currentQuestion = index;
    loadQuestion();
    updateQuestionsGrid();
    updateStats();
}

function loadQuestion() {
    if (questions.length === 0) {
        console.error('No questions loaded');
        return;
    }

    const question = questions[currentQuestion];

    const questionNumberEl = document.getElementById('questionNumber');
    const questionTextEl = document.getElementById('questionText');

    if (questionNumberEl) {
        questionNumberEl.textContent = `Câu hỏi ${currentQuestion + 1}`;
    }

    if (questionTextEl) {
        questionTextEl.textContent = question.text;
    }

    const answersContainer = document.getElementById('answersContainer');
    if (!answersContainer) {
        console.error('Answers container not found');
        return;
    }

    answersContainer.innerHTML = '';

    question.answers.forEach((answer, index) => {
        const answerDiv = document.createElement('div');
        answerDiv.className = 'answer-option';
        if (answers[currentQuestion] === index) {
            answerDiv.classList.add('selected');
        }

        answerDiv.innerHTML = `
            <div class="answer-radio"></div>
            <span>${answer}</span>
        `;

        answerDiv.onclick = () => selectAnswer(index);
        answersContainer.appendChild(answerDiv);
    });

    const progress = ((currentQuestion + 1) / questions.length) * 100;
    const progressFill = document.getElementById('progressFill');
    const progressText = document.getElementById('progressText');

    if (progressFill) {
        progressFill.style.width = `${progress}%`;
    }

    if (progressText) {
        progressText.textContent = `Câu ${currentQuestion + 1} / ${questions.length}`;
    }

    const btnPrev = document.getElementById('btnPrev');
    const btnNext = document.getElementById('btnNext');

    if (btnPrev) {
        btnPrev.disabled = currentQuestion === 0;
    }

    if (btnNext) {
        btnNext.disabled = false;
    }
}

function selectAnswer(answerIndex) {
    answers[currentQuestion] = answerIndex;

    const answerOptions = document.querySelectorAll('.answer-option');
    answerOptions.forEach((option, index) => {
        option.classList.toggle('selected', index === answerIndex);
    });

    updateQuestionsGrid();
    updateStats();
}

function nextQuestion() {
    if (currentQuestion < questions.length - 1) {
        currentQuestion++;
        loadQuestion();
        updateQuestionsGrid();
        updateStats();
    }
}

function previousQuestion() {
    if (currentQuestion > 0) {
        currentQuestion--;
        loadQuestion();
        updateQuestionsGrid();
        updateStats();
    }
}

function updateStats() {
    const answeredCount = Object.keys(answers).length;
    const remainingCount = questions.length - answeredCount;

    const answeredEl = document.getElementById('answeredCount');
    const remainingEl = document.getElementById('remainingCount');

    if (answeredEl) answeredEl.textContent = answeredCount;
    if (remainingEl) remainingEl.textContent = remainingCount;
}

// ===== TIMER FUNCTIONS =====

function startTimer() {
    startTime = new Date();

    timerInterval = setInterval(() => {
        const now = new Date();
        const diff = Math.floor((now - startTime) / 1000);
        const minutes = Math.floor(diff / 60);
        const seconds = diff % 60;

        const timerEl = document.getElementById('timerValue');
        if (timerEl) {
            timerEl.textContent =
                `${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`;
        }
    }, 1000);
}

function stopTimer() {
    if (timerInterval) {
        clearInterval(timerInterval);
        timerInterval = null;
    }
}

function getTimeSpent() {
    if (!startTime) return 0;
    const now = new Date();
    return Math.floor((now - startTime) / 1000);
}

// ===== TEST SUBMISSION =====

async function submitTest() {
    if (questions.length === 0) {
        alert('❌ Không có câu hỏi để submit!');
        return;
    }

    const unanswered = questions.length - Object.keys(answers).length;

    if (unanswered > 0) {
        const confirmSubmit = confirm(
            `⚠️ Bạn còn ${unanswered} câu chưa trả lời.\n\n` +
            `Kết quả có thể không chính xác.\n\n` +
            `Bạn có chắc muốn xem kết quả?`
        );

        if (!confirmSubmit) return;
    }

    stopTimer();

    const realUserId = window.currentUserId ? window.currentUserId : null;

    console.log("👤 Logged in User ID:", realUserId);

    const submissionData = {
        testId: testId || getTestIdFromUrl(),
        userId: realUserId,
        answers: {},
        timeSpent: getTimeSpent()
    };

    Object.keys(answers).forEach(questionIndex => {
        const question = questions[questionIndex];
        const answerIndex = answers[questionIndex];
        const option = question.options[answerIndex];
        submissionData.answers[question.id] = option.optionId;
    });

    console.log('📤 Submitting test:', submissionData);

    try {
        const btnSubmit = document.getElementById('btnSubmit');
        if (btnSubmit) {
            const originalText = btnSubmit.innerHTML;
            btnSubmit.innerHTML = '<i class="bi bi-hourglass-split"></i> Đang xử lý...';
            btnSubmit.disabled = true;

            const response = await fetch('/Test/SubmitTest', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(submissionData)
            });

            const result = await response.json();
            console.log('📥 Server response:', result);

            btnSubmit.innerHTML = originalText;
            btnSubmit.disabled = false;

            if (result.success && result.data) {
                displayResult(result.data);
                sessionId = result.data.sessionId;
            } else {
                alert('❌ ' + (result.message || 'Có lỗi xảy ra khi xử lý kết quả'));
            }
        }
    } catch (error) {
        console.error('❌ Error submitting test:', error);
        alert('❌ Không thể gửi kết quả! Vui lòng thử lại.');

        const btnSubmit = document.getElementById('btnSubmit');
        if (btnSubmit) {
            btnSubmit.innerHTML = '<i class="bi bi-check-circle"></i> Xem kết quả';
            btnSubmit.disabled = false;
        }
    }
}

// ===== DISPLAY RESULTS =====

function displayResult(data) {
    console.log('🎉 Displaying result:', data);

    // Hide test section
    const testSection = document.getElementById('test');
    if (testSection) {
        testSection.style.display = 'none';
    }

    // Show result section
    const resultSection = document.getElementById('resultSection');
    if (!resultSection) {
        console.error('Result section not found');
        return;
    }

    // Determine display method based on category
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

    // Show stats
    displayResultStats(data);

    // Show result section
    resultSection.style.display = 'block';
    resultSection.scrollIntoView({ behavior: 'smooth' });
}

// Display MBTI Result
function displayMBTIResult(data) {
    if (!data.personalityType) {
        displayGeneralResult(data);
        return;
    }

    const resultTypeEl = document.getElementById('resultType');
    const resultDescEl = document.getElementById('resultDescription');

    if (resultTypeEl) {
        resultTypeEl.textContent = `${data.personalityType.typeCode} - ${data.personalityType.typeName}`;
        if (data.personalityType.typeNickname) {
            resultTypeEl.textContent += ` (${data.personalityType.typeNickname})`;
        }
    }

    if (resultDescEl) {
        resultDescEl.textContent = data.personalityType.description || 'Khám phá tính cách độc đáo của bạn';
    }

    // Display MBTI radar chart
    if (data.dimensionScores && Object.keys(data.dimensionScores).length > 0) {
        displayMBTIRadarChart(data.dimensionScores);
    }

    // Fill strengths, weaknesses, careers, famous persons
    fillList('strengths', parseJSONArray(data.personalityType.strengths));
    fillList('weaknesses', parseJSONArray(data.personalityType.weaknesses));
    fillList('careers', parseJSONArray(data.personalityType.careerPaths));
    fillList('workStyle', parseJSONArray(data.personalityType.famousPersons));
}

function displayVARKResult(data) {
    const resultTypeEl = document.getElementById('resultType');
    const resultDescEl = document.getElementById('resultDescription');

    // Lấy thông tin từ Database trả về
    const pType = data.personalityType;
    const dimensions = data.dimensionScores || {};

    if (Object.keys(dimensions).length > 0) {
        displayVARKChart(dimensions);
    }

    if (pType) {
        console.log('✅ Hiển thị VARK từ Database:', pType.typeName);

        fillList('strengths', parseJSONArray(pType.strengths));
        fillList('weaknesses', parseJSONArray(pType.weaknesses));
        fillList('careers', parseJSONArray(pType.careerPaths));
        fillList('workStyle', parseJSONArray(pType.developmentAdvice));

    } else {
        console.warn('⚠️ Không tìm thấy dữ liệu trong DB, dùng Fallback JS.');

        let code = data.resultTypeCode;
        if (code === 'N/A') code = 'V';

        if (resultTypeEl) resultTypeEl.textContent = getVARKStyleName(code);
        if (resultDescEl) resultDescEl.textContent = `Bạn học tốt nhất qua ${getVARKDescription(code)}`;

        updateResultCardTitles('Cách Học', 'Lưu Ý', 'Công Cụ', 'Lời Khuyên');

        fillList('strengths', getVARKLearningTips(code));
        fillList('weaknesses', getVARKWeaknesses(code));
        fillList('careers', getVARKTools(code));
        fillList('workStyle', getVARKAdvice(code));
    }
}
function updateResultCardTitles(t1, t2, t3, t4) {
    const ids = ['resultCard1Title', 'resultCard2Title', 'resultCard3Title', 'resultCard4Title'];
    const titles = [t1, t2, t3, t4];
    ids.forEach((id, index) => {
        const el = document.getElementById(id);
        if (el) el.textContent = titles[index];
    });
}

// Helper nhỏ để đổi tiêu đề thẻ
function updateResultCardTitles(t1, t2, t3, t4) {
    const ids = ['resultCard1Title', 'resultCard2Title', 'resultCard3Title', 'resultCard4Title'];
    const titles = [t1, t2, t3, t4];
    ids.forEach((id, index) => {
        const el = document.getElementById(id);
        if (el) el.textContent = titles[index];
    });
}

// Display IQ Result
function displayIQResult(data) {
    const resultTypeEl = document.getElementById('resultType');
    const resultDescEl = document.getElementById('resultDescription');

    const iqScore = data.totalScore || 100;
    const category = data.resultTypeCode || 'Average';

    if (resultTypeEl) {
        resultTypeEl.textContent = `IQ Score: ${iqScore}`;
    }

    if (resultDescEl) {
        resultDescEl.textContent = `Xếp loại: ${category}`;
    }

    displayIQGauge(iqScore);

    fillList('strengths', getIQStrengths(iqScore));
    fillList('weaknesses', getIQWeaknesses(iqScore));
    fillList('careers', getIQCareers(category));
    fillList('workStyle', getIQRecommendations(iqScore));
}

// Display EQ Result
function displayEQResult(data) {
    const resultTypeEl = document.getElementById('resultType');
    const resultDescEl = document.getElementById('resultDescription');

    if (resultTypeEl) {
        resultTypeEl.textContent = 'Emotional Intelligence';
    }

    if (resultDescEl) {
        resultDescEl.textContent = data.resultSummary || 'Kết quả EQ của bạn';
    }

    displayEQRadarChart(data.dimensionScores);

    fillList('strengths', ['Self-awareness', 'Empathy', 'Social skills']);
    fillList('weaknesses', ['Stress management', 'Impulse control']);
    fillList('careers', ['Leadership', 'Counseling', 'Teaching']);
    fillList('workStyle', ['Team collaboration', 'Conflict resolution']);
}

// Display General Result
function displayGeneralResult(data) {
    const resultTypeEl = document.getElementById('resultType');
    const resultDescEl = document.getElementById('resultDescription');

    if (resultTypeEl) {
        resultTypeEl.textContent = 'Kết Quả Test';
    }

    if (resultDescEl) {
        resultDescEl.textContent = data.resultSummary || `Điểm số: ${data.totalScore}`;
    }

    fillList('strengths', ['Hoàn thành test']);
    fillList('weaknesses', []);
    fillList('careers', []);
    fillList('workStyle', []);
}

// Display Result Stats
function displayResultStats(data) {
    const resultStatsEl = document.getElementById('resultStats');
    if (!resultStatsEl) return;

    const completionRate = data.completionRate ||
        (data.totalQuestions > 0 ? Math.round((data.answeredQuestions / data.totalQuestions) * 100) : 0);

    const timeMinutes = Math.floor(data.timeSpent / 60);
    const timeSeconds = data.timeSpent % 60;

    resultStatsEl.innerHTML = `
        <div class="stat-item" style="text-align: center;">
            <div class="stat-value">${data.answeredQuestions} / ${data.totalQuestions}</div>
            <div class="stat-label">Câu đã trả lời</div>
        </div>
        <div class="stat-item" style="text-align: center;">
            <div class="stat-value">${completionRate}%</div>
            <div class="stat-label">Hoàn thành</div>
        </div>
        <div class="stat-item" style="text-align: center;">
            <div class="stat-value">${timeMinutes}:${String(timeSeconds).padStart(2, '0')}</div>
            <div class="stat-label">Thời gian</div>
        </div>
    `;
}

function displayVARKChart(dimensions) {
    const chartContainer = document.getElementById('chartContainer');
    const canvas = document.getElementById('resultChart');

    if (!chartContainer || !canvas) {
        console.warn('Chart container not found');
        return;
    }

    chartContainer.style.display = 'block';

    if (resultChart) {
        resultChart.destroy();
    }

    const labels = [];
    const values = [];
    const colors = [];

    const varkColors = {
        'V': '#3b82f6',
        'A': '#10b981',
        'R': '#f59e0b',
        'K': '#ef4444'
    };

    const sortedDimensions = Object.entries(dimensions)
        .sort((a, b) => b[1] - a[1]);

    sortedDimensions.forEach(([code, value]) => {
        const style = varkStyles[code];
        labels.push(style ? style.styleName : getVARKStyleName(code));
        values.push(value);
        colors.push(varkColors[code] || '#6b7280');
    });

    resultChart = new Chart(canvas, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'Điểm số',
                data: values,
                backgroundColor: colors,
                borderColor: colors,
                borderWidth: 2
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: true,
            plugins: {
                title: {
                    display: true,
                    text: 'Phong Cách Học Tập VARK',
                    font: { size: 18, weight: 'bold' },
                    color: '#ffffff'
                },
                legend: { display: false },
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            return `Điểm số: ${context.parsed.y}`;
                        }
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    title: { display: true, text: 'Điểm số', color: '#9ca3af' },
                    ticks: { color: '#9ca3af' },
                    grid: { color: 'rgba(156, 163, 175, 0.1)' }
                },
                x: {
                    title: { display: true, text: 'Phong cách học', color: '#9ca3af' },
                    ticks: { color: '#9ca3af' },
                    grid: { color: 'rgba(156, 163, 175, 0.1)' }
                }
            }
        }
    });
}

// Display IQ Gauge
function displayIQGauge(score) {
    const chartContainer = document.getElementById('chartContainer');
    const canvas = document.getElementById('resultChart');

    if (!chartContainer || !canvas) return;

    chartContainer.style.display = 'block';

    if (resultChart) {
        resultChart.destroy();
    }

    const iqRanges = [
        { min: 0, max: 70, label: 'Below Average', color: '#ef4444' },
        { min: 70, max: 80, label: 'Borderline', color: '#f59e0b' },
        { min: 80, max: 90, label: 'Low Average', color: '#fbbf24' },
        { min: 90, max: 110, label: 'Average', color: '#10b981' },
        { min: 110, max: 120, label: 'High Average', color: '#3b82f6' },
        { min: 120, max: 130, label: 'Superior', color: '#8b5cf6' },
        { min: 130, max: 145, label: 'Very Superior', color: '#ec4899' }
    ];

    const currentRange = iqRanges.find(r => score >= r.min && score < r.max) || iqRanges[3];

    resultChart = new Chart(canvas, {
        type: 'doughnut',
        data: {
            labels: iqRanges.map(r => r.label),
            datasets: [{
                data: iqRanges.map(r => r.max - r.min),
                backgroundColor: iqRanges.map((r, i) =>
                    r.label === currentRange.label ? r.color : r.color + '40'
                ),
                borderColor: iqRanges.map(r => r.color),
                borderWidth: 2
            }]
        },
        options: {
            responsive: true,
            plugins: {
                title: {
                    display: true,
                    text: `IQ Score: ${score} (${currentRange.label})`,
                    font: { size: 20, weight: 'bold' }
                },
                legend: { position: 'bottom' },
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            const range = iqRanges[context.dataIndex];
                            return `${range.label}: ${range.min}-${range.max}`;
                        }
                    }
                }
            }
        }
    });
}

// Display EQ Radar Chart
function displayEQRadarChart(dimensions) {
    const chartContainer = document.getElementById('chartContainer');
    const canvas = document.getElementById('resultChart');

    if (!chartContainer || !canvas) return;

    chartContainer.style.display = 'block';

    if (resultChart) {
        resultChart.destroy();
    }

    const labels = [];
    const values = [];

    Object.entries(dimensions).forEach(([key, value]) => {
        labels.push(key);
        values.push(value);
    });

    resultChart = new Chart(canvas, {
        type: 'radar',
        data: {
            labels: labels,
            datasets: [{
                label: 'EQ Scores',
                data: values,
                backgroundColor: 'rgba(167, 139, 250, 0.2)',
                borderColor: 'rgba(167, 139, 250, 1)',
                pointBackgroundColor: 'rgba(167, 139, 250, 1)',
                pointBorderColor: '#fff',
                pointHoverBackgroundColor: '#fff',
                pointHoverBorderColor: 'rgba(167, 139, 250, 1)',
                borderWidth: 2
            }]
        },
        options: {
            responsive: true,
            plugins: {
                title: {
                    display: true,
                    text: 'Emotional Intelligence Profile',
                    font: { size: 18, weight: 'bold' }
                },
                legend: { display: false }
            },
            scales: {
                r: {
                    beginAtZero: true,
                    ticks: { stepSize: 2 }
                }
            }
        }
    });
}

// Display MBTI Radar Chart
function displayMBTIRadarChart(dimensionScores) {
    const chartContainer = document.getElementById('chartContainer');
    const canvas = document.getElementById('resultChart');

    if (!chartContainer || !canvas) return;

    chartContainer.style.display = 'block';

    if (resultChart) {
        resultChart.destroy();
    }

    const dimensions = [
        { label: 'Extraversion', value: dimensionScores.E || 0 },
        { label: 'Introversion', value: dimensionScores.I || 0 },
        { label: 'Sensing', value: dimensionScores.S || 0 },
        { label: 'Intuition', value: dimensionScores.N || 0 },
        { label: 'Thinking', value: dimensionScores.T || 0 },
        { label: 'Feeling', value: dimensionScores.F || 0 },
        { label: 'Judging', value: dimensionScores.J || 0 },
        { label: 'Perceiving', value: dimensionScores.P || 0 }
    ];

    resultChart = new Chart(canvas, {
        type: 'radar',
        data: {
            labels: dimensions.map(d => d.label),
            datasets: [{
                label: 'MBTI Scores',
                data: dimensions.map(d => d.value),
                backgroundColor: 'rgba(236, 72, 153, 0.2)',
                borderColor: 'rgba(236, 72, 153, 1)',
                pointBackgroundColor: 'rgba(236, 72, 153, 1)',
                pointBorderColor: '#fff',
                pointHoverBackgroundColor: '#fff',
                pointHoverBorderColor: 'rgba(236, 72, 153, 1)',
                borderWidth: 2
            }]
        },
        options: {
            responsive: true,
            plugins: {
                title: {
                    display: true,
                    text: 'MBTI Personality Dimensions',
                    font: { size: 18, weight: 'bold' }
                },
                legend: { display: false }
            },
            scales: {
                r: {
                    beginAtZero: true,
                    ticks: { stepSize: 5 }
                }
            }
        }
    });
}

// ===== HELPER FUNCTIONS FOR IQ =====

function getIQStrengths(score) {
    if (score >= 130) {
        return [
            'Tư duy logic và phân tích xuất sắc',
            'Khả năng giải quyết vấn đề phức tạp',
            'Học hỏi và tiếp thu kiến thức rất nhanh',
            'Sáng tạo và tư duy trừu tượng cao'
        ];
    } else if (score >= 110) {
        return [
            'Tư duy logic tốt',
            'Khả năng phân tích và tổng hợp thông tin',
            'Học tập hiệu quả',
            'Giải quyết vấn đề tốt'
        ];
    } else if (score >= 90) {
        return [
            'Khả năng học tập ổn định',
            'Tư duy logic cơ bản',
            'Thích ứng với môi trường học tập',
            'Làm việc nhóm hiệu quả'
        ];
    } else {
        return [
            'Kiên trì và cố gắng',
            'Học qua kinh nghiệm thực tế',
            'Khả năng làm việc thủ công',
            'Trung thực và đáng tin cậy'
        ];
    }
}

function getIQWeaknesses(score) {
    if (score >= 130) {
        return [
            'Có thể bị cô lập xã hội',
            'Kỳ vọng cao từ người khác',
            'Dễ cảm thấy chán với công việc đơn giản'
        ];
    } else if (score >= 110) {
        return [
            'Đôi khi quá tự tin',
            'Cần thử thách trí tuệ thường xuyên'
        ];
    } else if (score >= 90) {
        return [
            'Cần thời gian để tiếp thu kiến thức phức tạp',
            'Học tập theo cách truyền thống'
        ];
    } else {
        return [
            'Khó tiếp thu kiến thức trừu tượng',
            'Cần hỗ trợ thêm trong học tập',
            'Học chậm hơn so với mức trung bình'
        ];
    }
}

function getIQCareers(category) {
    const careers = {
        'Very Superior': [
            'Nghiên cứu khoa học',
            'Giáo sư đại học',
            'Nhà phát minh',
            'Lập trình viên cao cấp',
            'Kỹ sư nghiên cứu'
        ],
        'Superior': [
            'Kỹ sư phần mềm',
            'Bác sĩ chuyên khoa',
            'Luật sư',
            'Nhà phân tích tài chính',
            'Kiến trúc sư'
        ],
        'High Average': [
            'Giáo viên',
            'Kế toán',
            'Quản lý dự án',
            'Marketing manager',
            'Nhà thiết kế'
        ],
        'Average': [
            'Nhân viên văn phòng',
            'Nhân viên bán hàng',
            'Kỹ thuật viên',
            'Điều dưỡng',
            'Thợ kỹ thuật'
        ]
    };
    return careers[category] || careers['Average'];
}

function getIQRecommendations(score) {
    if (score >= 130) {
        return [
            'Tìm kiếm môi trường làm việc thử thách',
            'Tham gia các dự án nghiên cứu',
            'Phát triển kỹ năng lãnh đạo',
            'Học các lĩnh vực chuyên sâu'
        ];
    } else if (score >= 110) {
        return [
            'Theo đuổi giáo dục đại học',
            'Phát triển kỹ năng chuyên môn',
            'Tham gia các khóa đào tạo nâng cao',
            'Xây dựng mạng lưới chuyên nghiệp'
        ];
    } else if (score >= 90) {
        return [
            'Học nghề hoặc đại học theo sở thích',
            'Phát triển kỹ năng thực hành',
            'Tham gia các khóa đào tạo nghề',
            'Xây dựng kinh nghiệm làm việc'
        ];
    } else {
        return [
            'Học nghề thực hành',
            'Tìm mentor hỗ trợ',
            'Học qua kinh nghiệm thực tế',
            'Phát triển kỹ năng tay nghề'
        ];
    }
}

//// ===== VARK FALLBACK HELPERS =====

//function getVARKStyleName(code) {
//    const names = {
//        'V': 'Visual (Hình ảnh)',
//        'A': 'Aural (Âm thanh)',
//        'R': 'Read/Write (Đọc viết)',
//        'K': 'Kinesthetic (Thực hành)'
//    };
//    return names[code] || 'Unknown';
//}

//function getVARKDescription(code) {
//    const descriptions = {
//        'V': 'hình ảnh, sơ đồ, và biểu đồ',
//        'A': 'nghe giảng, thảo luận, và podcast',
//        'R': 'đọc sách, viết ghi chú, và tài liệu văn bản',
//        'K': 'thực hành, hoạt động tay chân, và kinh nghiệm thực tế'
//    };
//    return descriptions[code] || 'các phương pháp học tập đa dạng';
//}

//function getVARKLearningTips(code) {
//    const tips = {
//        'V': [
//            'Sử dụng mind maps và sơ đồ tư duy',
//            'Xem video giảng dạy',
//            'Vẽ hình minh họa cho concepts',
//            'Dùng màu sắc để highlight thông tin quan trọng'
//        ],
//        'A': [
//            'Nghe audio books và podcasts',
//            'Tham gia thảo luận nhóm',
//            'Đọc to nội dung cần học',
//            'Ghi âm bài giảng để nghe lại'
//        ],
//        'R': [
//            'Viết tóm tắt và ghi chú chi tiết',
//            'Đọc sách và tài liệu',
//            'Làm bài tập viết',
//            'Tạo danh sách và checklist'
//        ],
//        'K': [
//            'Thực hành qua dự án thực tế',
//            'Làm thí nghiệm và demo',
//            'Học qua hoạt động nhóm',
//            'Break time thường xuyên để vận động'
//        ]
//    };
//    return tips[code] || ['Học tập đa dạng phương pháp'];
//}

//function getVARKWeaknesses(code) {
//    const weaknesses = {
//        'V': [
//            'Khó tiếp thu qua nghe',
//            'Cần nhiều hình ảnh minh họa',
//            'Dễ mất tập trung nếu thiếu visual aids'
//        ],
//        'A': [
//            'Khó nhớ khi chỉ đọc',
//            'Cần môi trường yên tĩnh để học',
//            'Dễ bị phân tâm bởi âm thanh xung quanh'
//        ],
//        'R': [
//            'Khó tiếp thu qua thuyết trình',
//            'Cần thời gian để đọc và ghi chú',
//            'Ít hiệu quả với video không có phụ đề'
//        ],
//        'K': [
//            'Khó ngồi yên lâu',
//            'Cần thực hành để hiểu',
//            'Học chậm hơn nếu chỉ lý thuyết'
//        ]
//    };
//    return weaknesses[code] || ['N/A'];
//}

//function getVARKTools(code) {
//    const tools = {
//        'V': [
//            'Mind mapping software (MindMeister, XMind)',
//            'Flashcards với hình ảnh (Quizlet)',
//            'Video tutorials (YouTube, Khan Academy)',
//            'Infographics và charts'
//        ],
//        'A': [
//            'Podcasts và audiobooks',
//            'Recording lectures',
//            'Text-to-speech tools',
//            'Group discussions và study groups'
//        ],
//        'R': [
//            'Note-taking apps (Notion, Evernote)',
//            'E-books và PDF readers',
//            'Summarization tools',
//            'Writing exercises'
//        ],
//        'K': [
//            'Lab experiments',
//            'Project-based learning platforms',
//            'Interactive simulations',
//            'Field trips và practical workshops'
//        ]
//    };
//    return tools[code] || ['N/A'];
//}

//function getVARKAdvice(code) {
//    const advice = {
//        'V': [
//            'Tạo sơ đồ tư duy cho mỗi chủ đề',
//            'Dùng màu sắc để phân loại thông tin',
//            'Xem video giảng dạy trước khi đọc sách',
//            'Vẽ diagrams để ghi nhớ concepts'
//        ],
//        'A': [
//            'Đọc to nội dung cần học',
//            'Tham gia discussions nhiều hơn',
//            'Record và nghe lại bài giảng',
//            'Giải thích concepts cho người khác'
//        ],
//        'R': [
//            'Viết tóm tắt sau mỗi bài học',
//            'Tạo glossary riêng',
//            'Đọc nhiều tài liệu tham khảo',
//            'Làm bài tập viết thường xuyên'
//        ],
//        'K': [
//            'Tìm cơ hội thực hành ngay',
//            'Tham gia labs và workshops',
//            'Học qua dự án thực tế',
//            'Take breaks để vận động'
//        ]
//    };
//    return advice[code] || ['N/A'];
//}

// Helper function to fill lists
function fillList(elementId, items) {
    const listEl = document.getElementById(elementId);
    if (!listEl) return;

    listEl.innerHTML = '';
    if (!items || items.length === 0) {
        const li = document.createElement('li');
        li.textContent = 'Không có dữ liệu';
        li.style.color = '#9ca3af';
        listEl.appendChild(li);
        return;
    }

    items.forEach(item => {
        const li = document.createElement('li');
        li.textContent = item;
        listEl.appendChild(li);
    });
}

// ===== INITIALIZE ON PAGE LOAD =====
document.addEventListener('DOMContentLoaded', async () => {
    console.log('🚀 Test Page Loaded');
    await initTest();
});

// Display IQ Result
function displayIQResult(data) {
    const resultTypeEl = document.getElementById('resultType');
    const resultDescEl = document.getElementById('resultDescription');

    const iqScore = data.totalScore || 100;
    const category = data.resultTypeCode || 'Average';

    if (resultTypeEl) {
        resultTypeEl.textContent = `IQ Score: ${iqScore}`;
    }

    if (resultDescEl) {
        resultDescEl.textContent = `Xếp loại: ${category}`;
    }

    displayIQGauge(iqScore);

    fillList('strengths', getIQStrengths(iqScore));
    fillList('weaknesses', getIQWeaknesses(iqScore));
    fillList('careers', getIQCareers(category));
    fillList('workStyle', getIQRecommendations(iqScore));
}

// Display EQ Result
function displayEQResult(data) {
    const resultTypeEl = document.getElementById('resultType');
    const resultDescEl = document.getElementById('resultDescription');

    if (resultTypeEl) {
        resultTypeEl.textContent = 'Emotional Intelligence';
    }

    if (resultDescEl) {
        resultDescEl.textContent = data.resultSummary || 'Kết quả EQ của bạn';
    }

    displayEQRadarChart(data.dimensionScores);

    fillList('strengths', ['Self-awareness', 'Empathy', 'Social skills']);
    fillList('weaknesses', ['Stress management', 'Impulse control']);
    fillList('careers', ['Leadership', 'Counseling', 'Teaching']);
    fillList('workStyle', ['Team collaboration', 'Conflict resolution']);
}

// Display General Result
function displayGeneralResult(data) {
    const resultTypeEl = document.getElementById('resultType');
    const resultDescEl = document.getElementById('resultDescription');

    if (resultTypeEl) {
        resultTypeEl.textContent = 'Kết Quả Test';
    }

    if (resultDescEl) {
        resultDescEl.textContent = data.resultSummary || `Điểm số: ${data.totalScore}`;
    }

    fillList('strengths', ['Hoàn thành test']);
    fillList('weaknesses', []);
    fillList('careers', []);
    fillList('workStyle', []);
}

// Display Result Stats
function displayResultStats(data) {
    const resultStatsEl = document.getElementById('resultStats');
    if (!resultStatsEl) return;

    const completionRate = data.completionRate ||
        (data.totalQuestions > 0 ? Math.round((data.answeredQuestions / data.totalQuestions) * 100) : 0);

    const timeMinutes = Math.floor(data.timeSpent / 60);
    const timeSeconds = data.timeSpent % 60;

    resultStatsEl.innerHTML = `
        <div class="stat-item" style="text-align: center;">
            <div class="stat-value">${data.answeredQuestions} / ${data.totalQuestions}</div>
            <div class="stat-label">Câu đã trả lời</div>
        </div>
        <div class="stat-item" style="text-align: center;">
            <div class="stat-value">${completionRate}%</div>
            <div class="stat-label">Hoàn thành</div>
        </div>
        <div class="stat-item" style="text-align: center;">
            <div class="stat-value">${timeMinutes}:${String(timeSeconds).padStart(2, '0')}</div>
            <div class="stat-label">Thời gian</div>
        </div>
    `;
}

function displayVARKChart(dimensions) {
    const chartContainer = document.getElementById('chartContainer');
    const canvas = document.getElementById('resultChart');

    if (!chartContainer || !canvas) {
        console.warn('Chart container not found');
        return;
    }

    chartContainer.style.display = 'block';

    if (resultChart) {
        resultChart.destroy();
    }

    const labels = [];
    const values = [];
    const colors = [];

    const varkColors = {
        'V': '#3b82f6',
        'A': '#10b981',
        'R': '#f59e0b',
        'K': '#ef4444'
    };

    const sortedDimensions = Object.entries(dimensions)
        .sort((a, b) => b[1] - a[1]);

    sortedDimensions.forEach(([code, value]) => {
        const style = varkStyles[code];
        labels.push(style ? style.styleName : getVARKStyleName(code));
        values.push(value);
        colors.push(varkColors[code] || '#6b7280');
    });

    resultChart = new Chart(canvas, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'Điểm số',
                data: values,
                backgroundColor: colors,
                borderColor: colors,
                borderWidth: 2
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: true,
            plugins: {
                title: {
                    display: true,
                    text: 'Phong Cách Học Tập VARK',
                    font: { size: 18, weight: 'bold' },
                    color: '#ffffff'
                },
                legend: { display: false },
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            return `Điểm số: ${context.parsed.y}`;
                        }
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    title: { display: true, text: 'Điểm số', color: '#9ca3af' },
                    ticks: { color: '#9ca3af' },
                    grid: { color: 'rgba(156, 163, 175, 0.1)' }
                },
                x: {
                    title: { display: true, text: 'Phong cách học', color: '#9ca3af' },
                    ticks: { color: '#9ca3af' },
                    grid: { color: 'rgba(156, 163, 175, 0.1)' }
                }
            }
        }
    });
}

// Display IQ Gauge
function displayIQGauge(score) {
    const chartContainer = document.getElementById('chartContainer');
    const canvas = document.getElementById('resultChart');

    if (!chartContainer || !canvas) return;

    chartContainer.style.display = 'block';

    if (resultChart) {
        resultChart.destroy();
    }

    const iqRanges = [
        { min: 0, max: 70, label: 'Below Average', color: '#ef4444' },
        { min: 70, max: 80, label: 'Borderline', color: '#f59e0b' },
        { min: 80, max: 90, label: 'Low Average', color: '#fbbf24' },
        { min: 90, max: 110, label: 'Average', color: '#10b981' },
        { min: 110, max: 120, label: 'High Average', color: '#3b82f6' },
        { min: 120, max: 130, label: 'Superior', color: '#8b5cf6' },
        { min: 130, max: 145, label: 'Very Superior', color: '#ec4899' }
    ];

    const currentRange = iqRanges.find(r => score >= r.min && score < r.max) || iqRanges[3];

    resultChart = new Chart(canvas, {
        type: 'doughnut',
        data: {
            labels: iqRanges.map(r => r.label),
            datasets: [{
                data: iqRanges.map(r => r.max - r.min),
                backgroundColor: iqRanges.map((r, i) =>
                    r.label === currentRange.label ? r.color : r.color + '40'
                ),
                borderColor: iqRanges.map(r => r.color),
                borderWidth: 2
            }]
        },
        options: {
            responsive: true,
            plugins: {
                title: {
                    display: true,
                    text: `IQ Score: ${score} (${currentRange.label})`,
                    font: { size: 20, weight: 'bold' }
                },
                legend: { position: 'bottom' },
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            const range = iqRanges[context.dataIndex];
                            return `${range.label}: ${range.min}-${range.max}`;
                        }
                    }
                }
            }
        }
    });
}

// Display EQ Radar Chart
function displayEQRadarChart(dimensions) {
    const chartContainer = document.getElementById('chartContainer');
    const canvas = document.getElementById('resultChart');

    if (!chartContainer || !canvas) return;

    chartContainer.style.display = 'block';

    if (resultChart) {
        resultChart.destroy();
    }

    const labels = [];
    const values = [];

    Object.entries(dimensions).forEach(([key, value]) => {
        labels.push(key);
        values.push(value);
    });

    resultChart = new Chart(canvas, {
        type: 'radar',
        data: {
            labels: labels,
            datasets: [{
                label: 'EQ Scores',
                data: values,
                backgroundColor: 'rgba(167, 139, 250, 0.2)',
                borderColor: 'rgba(167, 139, 250, 1)',
                pointBackgroundColor: 'rgba(167, 139, 250, 1)',
                pointBorderColor: '#fff',
                pointHoverBackgroundColor: '#fff',
                pointHoverBorderColor: 'rgba(167, 139, 250, 1)',
                borderWidth: 2
            }]
        },
        options: {
            responsive: true,
            plugins: {
                title: {
                    display: true,
                    text: 'Emotional Intelligence Profile',
                    font: { size: 18, weight: 'bold' }
                },
                legend: { display: false }
            },
            scales: {
                r: {
                    beginAtZero: true,
                    ticks: { stepSize: 2 }
                }
            }
        }
    });
}

// Display MBTI Radar Chart
function displayMBTIRadarChart(dimensionScores) {
    const chartContainer = document.getElementById('chartContainer');
    const canvas = document.getElementById('resultChart');

    if (!chartContainer || !canvas) return;

    chartContainer.style.display = 'block';

    if (resultChart) {
        resultChart.destroy();
    }

    const dimensions = [
        { label: 'Extraversion', value: dimensionScores.E || 0 },
        { label: 'Introversion', value: dimensionScores.I || 0 },
        { label: 'Sensing', value: dimensionScores.S || 0 },
        { label: 'Intuition', value: dimensionScores.N || 0 },
        { label: 'Thinking', value: dimensionScores.T || 0 },
        { label: 'Feeling', value: dimensionScores.F || 0 },
        { label: 'Judging', value: dimensionScores.J || 0 },
        { label: 'Perceiving', value: dimensionScores.P || 0 }
    ];

    resultChart = new Chart(canvas, {
        type: 'radar',
        data: {
            labels: dimensions.map(d => d.label),
            datasets: [{
                label: 'MBTI Scores',
                data: dimensions.map(d => d.value),
                backgroundColor: 'rgba(236, 72, 153, 0.2)',
                borderColor: 'rgba(236, 72, 153, 1)',
                pointBackgroundColor: 'rgba(236, 72, 153, 1)',
                pointBorderColor: '#fff',
                pointHoverBackgroundColor: '#fff',
                pointHoverBorderColor: 'rgba(236, 72, 153, 1)',
                borderWidth: 2
            }]
        },
        options: {
            responsive: true,
            plugins: {
                title: {
                    display: true,
                    text: 'MBTI Personality Dimensions',
                    font: { size: 18, weight: 'bold' }
                },
                legend: { display: false }
            },
            scales: {
                r: {
                    beginAtZero: true,
                    ticks: { stepSize: 5 }
                }
            }
        }
    });
}

// ===== HELPER FUNCTIONS FOR IQ =====

function getIQStrengths(score) {
    if (score >= 130) {
        return [
            'Tư duy logic và phân tích xuất sắc',
            'Khả năng giải quyết vấn đề phức tạp',
            'Học hỏi và tiếp thu kiến thức rất nhanh',
            'Sáng tạo và tư duy trừu tượng cao'
        ];
    } else if (score >= 110) {
        return [
            'Tư duy logic tốt',
            'Khả năng phân tích và tổng hợp thông tin',
            'Học tập hiệu quả',
            'Giải quyết vấn đề tốt'
        ];
    } else if (score >= 90) {
        return [
            'Khả năng học tập ổn định',
            'Tư duy logic cơ bản',
            'Thích ứng với môi trường học tập',
            'Làm việc nhóm hiệu quả'
        ];
    } else {
        return [
            'Kiên trì và cố gắng',
            'Học qua kinh nghiệm thực tế',
            'Khả năng làm việc thủ công',
            'Trung thực và đáng tin cậy'
        ];
    }
}

function getIQWeaknesses(score) {
    if (score >= 130) {
        return [
            'Có thể bị cô lập xã hội',
            'Kỳ vọng cao từ người khác',
            'Dễ cảm thấy chán với công việc đơn giản'
        ];
    } else if (score >= 110) {
        return [
            'Đôi khi quá tự tin',
            'Cần thử thách trí tuệ thường xuyên'
        ];
    } else if (score >= 90) {
        return [
            'Cần thời gian để tiếp thu kiến thức phức tạp',
            'Học tập theo cách truyền thống'
        ];
    } else {
        return [
            'Khó tiếp thu kiến thức trừu tượng',
            'Cần hỗ trợ thêm trong học tập',
            'Học chậm hơn so với mức trung bình'
        ];
    }
}

function getIQCareers(category) {
    const careers = {
        'Very Superior': [
            'Nghiên cứu khoa học',
            'Giáo sư đại học',
            'Nhà phát minh',
            'Lập trình viên cao cấp',
            'Kỹ sư nghiên cứu'
        ],
        'Superior': [
            'Kỹ sư phần mềm',
            'Bác sĩ chuyên khoa',
            'Luật sư',
            'Nhà phân tích tài chính',
            'Kiến trúc sư'
        ],
        'High Average': [
            'Giáo viên',
            'Kế toán',
            'Quản lý dự án',
            'Marketing manager',
            'Nhà thiết kế'
        ],
        'Average': [
            'Nhân viên văn phòng',
            'Nhân viên bán hàng',
            'Kỹ thuật viên',
            'Điều dưỡng',
            'Thợ kỹ thuật'
        ]
    };
    return careers[category] || careers['Average'];
}

function getIQRecommendations(score) {
    if (score >= 130) {
        return [
            'Tìm kiếm môi trường làm việc thử thách',
            'Tham gia các dự án nghiên cứu',
            'Phát triển kỹ năng lãnh đạo',
            'Học các lĩnh vực chuyên sâu'
        ];
    } else if (score >= 110) {
        return [
            'Theo đuổi giáo dục đại học',
            'Phát triển kỹ năng chuyên môn',
            'Tham gia các khóa đào tạo nâng cao',
            'Xây dựng mạng lưới chuyên nghiệp'
        ];
    } else if (score >= 90) {
        return [
            'Học nghề hoặc đại học theo sở thích',
            'Phát triển kỹ năng thực hành',
            'Tham gia các khóa đào tạo nghề',
            'Xây dựng kinh nghiệm làm việc'
        ];
    } else {
        return [
            'Học nghề thực hành',
            'Tìm mentor hỗ trợ',
            'Học qua kinh nghiệm thực tế',
            'Phát triển kỹ năng tay nghề'
        ];
    }
}

// ===== VARK FALLBACK HELPERS =====

function getVARKStyleName(code) {
    const names = {
        'V': 'Visual (Hình ảnh)',
        'A': 'Aural (Âm thanh)',
        'R': 'Read/Write (Đọc viết)',
        'K': 'Kinesthetic (Thực hành)'
    };
    return names[code] || 'Unknown';
}

function getVARKDescription(code) {
    const descriptions = {
        'V': 'hình ảnh, sơ đồ, và biểu đồ',
        'A': 'nghe giảng, thảo luận, và podcast',
        'R': 'đọc sách, viết ghi chú, và tài liệu văn bản',
        'K': 'thực hành, hoạt động tay chân, và kinh nghiệm thực tế'
    };
    return descriptions[code] || 'các phương pháp học tập đa dạng';
}

function getVARKLearningTips(code) {
    const tips = {
        'V': [
            'Sử dụng mind maps và sơ đồ tư duy',
            'Xem video giảng dạy',
            'Vẽ hình minh họa cho concepts',
            'Dùng màu sắc để highlight thông tin quan trọng'
        ],
        'A': [
            'Nghe audio books và podcasts',
            'Tham gia thảo luận nhóm',
            'Đọc to nội dung cần học',
            'Ghi âm bài giảng để nghe lại'
        ],
        'R': [
            'Viết tóm tắt và ghi chú chi tiết',
            'Đọc sách và tài liệu',
            'Làm bài tập viết',
            'Tạo danh sách và checklist'
        ],
        'K': [
            'Thực hành qua dự án thực tế',
            'Làm thí nghiệm và demo',
            'Học qua hoạt động nhóm',
            'Break time thường xuyên để vận động'
        ]
    };
    return tips[code] || ['Học tập đa dạng phương pháp'];
}

function getVARKWeaknesses(code) {
    const weaknesses = {
        'V': [
            'Khó tiếp thu qua nghe',
            'Cần nhiều hình ảnh minh họa',
            'Dễ mất tập trung nếu thiếu visual aids'
        ],
        'A': [
            'Khó nhớ khi chỉ đọc',
            'Cần môi trường yên tĩnh để học',
            'Dễ bị phân tâm bởi âm thanh xung quanh'
        ],
        'R': [
            'Khó tiếp thu qua thuyết trình',
            'Cần thời gian để đọc và ghi chú',
            'Ít hiệu quả với video không có phụ đề'
        ],
        'K': [
            'Khó ngồi yên lâu',
            'Cần thực hành để hiểu',
            'Học chậm hơn nếu chỉ lý thuyết'
        ]
    };
    return weaknesses[code] || ['N/A'];
}

function getVARKTools(code) {
    const tools = {
        'V': [
            'Mind mapping software (MindMeister, XMind)',
            'Flashcards với hình ảnh (Quizlet)',
            'Video tutorials (YouTube, Khan Academy)',
            'Infographics và charts'
        ],
        'A': [
            'Podcasts và audiobooks',
            'Recording lectures',
            'Text-to-speech tools',
            'Group discussions và study groups'
        ],
        'R': [
            'Note-taking apps (Notion, Evernote)',
            'E-books và PDF readers',
            'Summarization tools',
            'Writing exercises'
        ],
        'K': [
            'Lab experiments',
            'Project-based learning platforms',
            'Interactive simulations',
            'Field trips và practical workshops'
        ]
    };
    return tools[code] || ['N/A'];
}

function getVARKAdvice(code) {
    const advice = {
        'V': [
            'Tạo sơ đồ tư duy cho mỗi chủ đề',
            'Dùng màu sắc để phân loại thông tin',
            'Xem video giảng dạy trước khi đọc sách',
            'Vẽ diagrams để ghi nhớ concepts'
        ],
        'A': [
            'Đọc to nội dung cần học',
            'Tham gia discussions nhiều hơn',
            'Record và nghe lại bài giảng',
            'Giải thích concepts cho người khác'
        ],
        'R': [
            'Viết tóm tắt sau mỗi bài học',
            'Tạo glossary riêng',
            'Đọc nhiều tài liệu tham khảo',
            'Làm bài tập viết thường xuyên'
        ],
        'K': [
            'Tìm cơ hội thực hành ngay',
            'Tham gia labs và workshops',
            'Học qua dự án thực tế',
            'Take breaks để vận động'
        ]
    };
    return advice[code] || ['N/A'];
}

// Helper function to fill lists
function fillList(elementId, items) {
    const listEl = document.getElementById(elementId);
    if (!listEl) return;

    listEl.innerHTML = '';
    if (!items || items.length === 0) {
        const li = document.createElement('li');
        li.textContent = 'Không có dữ liệu';
        li.style.color = '#9ca3af';
        listEl.appendChild(li);
        return;
    }

    items.forEach(item => {
        const li = document.createElement('li');
        li.textContent = item;
        listEl.appendChild(li);
    });
}

document.addEventListener('DOMContentLoaded', async () => {
    console.log('🚀 Test Page Loaded');
    await initTest();
});