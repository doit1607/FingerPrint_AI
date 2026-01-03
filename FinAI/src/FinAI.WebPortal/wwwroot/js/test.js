// MBTI Test - Load data from API
let mbtiQuestions = []; // Sẽ load từ API
let mbtiTypes = {}; // Sẽ load từ API nếu cần

// Test State
let currentQuestion = 0;
let answers = {};
let scores = { E: 0, I: 0, S: 0, N: 0, T: 0, F: 0, J: 0, P: 0 };
let startTime = null;
let timerInterval = null;
let sessionId = null;

// ✅ ĐÚNG - Load Questions from API và GÁN vào mbtiQuestions
async function loadQuestionsFromAPI(testId) {
    // ✅ Validate testId
    if (!testId || isNaN(testId) || parseInt(testId) <= 0) {
        console.error('Invalid testId provided:', testId);
        showError('TestId không hợp lệ');
        return false;
    }

    try {
        console.log(`Loading questions for testId: ${testId}`);
        
        const response = await fetch(`/Test/GetQuestions?testId=${testId}`);
        
        if (!response.ok) {
            throw new Error(`HTTP ${response.status}: ${response.statusText}`);
        }
        
        const result = await response.json();
        console.log('API Response:', result);
        
        if (result.success && result.data && result.data.length > 0) {
            // ✅ GÁN dữ liệu vào mbtiQuestions
            mbtiQuestions = result.data.map(q => ({
                id: q.questionId,
                text: q.questionText,
                dimension: q.scoreDimension || getDimensionFromType(q.questionType),
                category: q.questionCategory,
                answers: q.options.map(opt => opt.optionText),
                options: q.options, // Lưu full options để submit
                type: q.questionType,
                displayOrder: q.displayOrder
            }));
            
            console.log(`✅ Loaded ${mbtiQuestions.length} questions into array`);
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

// ✅ Helper function to extract dimension from question type or category
function getDimensionFromType(questionType) {
    // Fallback logic if dimension not provided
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
    const container = document.getElementById('questionsContainer');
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

// ✅ Initialize Test
async function initTest() {
    console.log('🚀 Initializing test...');
    
    currentQuestion = 0;
    answers = {};
    scores = { E: 0, I: 0, S: 0, N: 0, T: 0, F: 0, J: 0, P: 0 };

    // Hide result section
    const resultSection = document.getElementById('resultSection');
    if (resultSection) {
        resultSection.style.display = 'none';
    }

    // ✅ Load questions if not loaded
    if (mbtiQuestions.length === 0) {
        const testId = getTestIdFromUrl();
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

    console.log(`✅ Test initialized with ${mbtiQuestions.length} questions`);

    // Initialize questions grid
    initQuestionsGrid();

    // Load first question
    loadQuestion();

    // Start timer
    startTimer();

    // Update stats
    updateStats();

    // Scroll to test section
    const testSection = document.getElementById('test');
    if (testSection) {
        testSection.scrollIntoView({ behavior: 'smooth' });
    }
}

// ✅ Get TestId from URL
function getTestIdFromUrl() {
    const urlParams = new URLSearchParams(window.location.search);
    const testId = urlParams.get('testId');
    
    console.log('URL:', window.location.href);
    console.log('TestId from URL:', testId);
    
    if (!testId || isNaN(testId) || parseInt(testId) <= 0) {
        console.error('Invalid testId:', testId);
        return null;
    }
    
    return parseInt(testId);
}

// Initialize Questions Grid in Sidebar
function initQuestionsGrid() {
    const grid = document.getElementById('questionsGrid');
    if (!grid) {
        console.warn('Questions grid container not found');
        return;
    }

    grid.innerHTML = '';

    for (let i = 0; i < mbtiQuestions.length; i++) {
        const dot = document.createElement('div');
        dot.className = 'question-dot';
        dot.textContent = i + 1;
        dot.onclick = () => goToQuestion(i);
        grid.appendChild(dot);
    }

    updateQuestionsGrid();
}

// Update Questions Grid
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

// Go to specific question
function goToQuestion(index) {
    if (index < 0 || index >= mbtiQuestions.length) {
        console.warn('Invalid question index:', index);
        return;
    }

    currentQuestion = index;
    loadQuestion();
    updateQuestionsGrid();
    updateStats();
}

// Load Question
function loadQuestion() {
    if (mbtiQuestions.length === 0) {
        console.error('No questions loaded');
        return;
    }

    const question = mbtiQuestions[currentQuestion];
    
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

    // Update progress
    const progress = ((currentQuestion + 1) / mbtiQuestions.length) * 100;
    const progressFill = document.getElementById('progressFill');
    const progressText = document.getElementById('progressText');
    
    if (progressFill) {
        progressFill.style.width = `${progress}%`;
    }
    
    if (progressText) {
        progressText.textContent = `Câu ${currentQuestion + 1} / ${mbtiQuestions.length}`;
    }

    // Update buttons
    const btnPrev = document.getElementById('btnPrev');
    const btnNext = document.getElementById('btnNext');
    
    if (btnPrev) {
        btnPrev.disabled = currentQuestion === 0;
    }
    
    if (btnNext) {
        btnNext.disabled = false;
    }
}

// Select Answer
function selectAnswer(answerIndex) {
    answers[currentQuestion] = answerIndex;
    
    // Update UI
    const answerOptions = document.querySelectorAll('.answer-option');
    answerOptions.forEach((option, index) => {
        option.classList.toggle('selected', index === answerIndex);
    });

    updateQuestionsGrid();
    updateStats();
}

// Navigation
function nextQuestion() {
    if (currentQuestion < mbtiQuestions.length - 1) {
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

// Update Stats
function updateStats() {
    const answeredCount = Object.keys(answers).length;
    const remainingCount = mbtiQuestions.length - answeredCount;

    const answeredEl = document.getElementById('answeredCount');
    const remainingEl = document.getElementById('remainingCount');
    
    if (answeredEl) answeredEl.textContent = answeredCount;
    if (remainingEl) remainingEl.textContent = remainingCount;
}

// Timer Functions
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

// ✅ Submit Test
async function submitTest() {
    if (mbtiQuestions.length === 0) {
        alert('❌ Không có câu hỏi để submit!');
        return;
    }

    const unanswered = mbtiQuestions.length - Object.keys(answers).length;
    
    if (unanswered > 0) {
        const confirmSubmit = confirm(
            `⚠️ Bạn còn ${unanswered} câu chưa trả lời.\n\n` +
            `Kết quả có thể không chính xác.\n\n` +
            `Bạn có chắc muốn xem kết quả?`
        );
        
        if (!confirmSubmit) return;
    }

    stopTimer();

    const submissionData = {
        userId: null,
        answers: {},
        timeSpent: getTimeSpent()
    };

    Object.keys(answers).forEach(questionIndex => {
        const question = mbtiQuestions[questionIndex];
        const answerIndex = answers[questionIndex];
        const option = question.options[answerIndex];
        
        submissionData.answers[question.id] = option.optionId;
    });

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

            btnSubmit.innerHTML = originalText;
            btnSubmit.disabled = false;

            if (result.success && result.result) {
                displayResult(result.result);
                sessionId = result.sessionId;
            } else {
                alert('❌ ' + (result.message || 'Có lỗi xảy ra'));
            }
        }
    } catch (error) {
        console.error('Error submitting test:', error);
        alert('❌ Không thể gửi kết quả!');
    }
}

// Display Result (giữ nguyên code cũ)
function displayResult(result) {
    const resultSection = document.getElementById('resultSection');
    if (!resultSection) return;

    document.getElementById('resultType').textContent = result.typeName || result.typeCode;
    document.getElementById('resultDescription').textContent = result.description;

    // Fill strengths
    const strengthsList = document.getElementById('strengths');
    strengthsList.innerHTML = '';
    result.strengths.forEach(strength => {
        const li = document.createElement('li');
        li.textContent = strength;
        strengthsList.appendChild(li);
    });

    // Fill weaknesses
    const weaknessesList = document.getElementById('weaknesses');
    weaknessesList.innerHTML = '';
    result.weaknesses.forEach(weakness => {
        const li = document.createElement('li');
        li.textContent = weakness;
        weaknessesList.appendChild(li);
    });

    // Fill careers
    const careersList = document.getElementById('careers');
    careersList.innerHTML = '';
    result.careers.forEach(career => {
        const li = document.createElement('li');
        li.textContent = career;
        careersList.appendChild(li);
    });

    // Fill work style
    const workStyleList = document.getElementById('workStyle');
    workStyleList.innerHTML = '';
    (result.workStyle || []).forEach(style => {
        const li = document.createElement('li');
        li.textContent = style;
        workStyleList.appendChild(li);
    });

    // Show result section
    resultSection.style.display = 'block';
    resultSection.scrollIntoView({ behavior: 'smooth' });
}

// Helper functions (giữ nguyên)
function downloadResult() {
    alert('Tính năng đang phát triển!');
}

function retakeTest() {
    if (confirm('Làm lại bài test?')) {
        initTest();
    }
}

function shareResult() {
    alert('Tính năng đang phát triển!');
}

// ✅ Initialize on page load
document.addEventListener('DOMContentLoaded', async () => {
    console.log('🚀 MBTI Test Page Loaded');
    await initTest();
});