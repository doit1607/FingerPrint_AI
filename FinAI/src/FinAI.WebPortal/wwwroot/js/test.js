// ===== TEST PAGE JAVASCRIPT =====
let questions = [];
let currentQuestion = 0;
let answers = {};
let startTime = null;
let timerInterval = null;
let testId = null;

// ===== HELPER FUNCTIONS =====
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
                dimension: q.scoreDimension,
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
                const sessionId = result.data.sessionId;
                window.location.href = `/Result/Index?sessionId=${sessionId}`;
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

// ===== INITIALIZE ON PAGE LOAD =====
document.addEventListener('DOMContentLoaded', async () => {
    console.log('🚀 Test Page Loaded');
    await initTest();
});