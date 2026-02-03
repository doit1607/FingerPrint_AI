# MBTI Test - Logic Tính Điểm và Xác Định Personality Type

## Tổng Quan

MBTI (Myers-Briggs Type Indicator) là bài test tính cách dựa trên 4 cặp chiều đối lập:
- **E/I**: Extroversion (Hướng ngoại) vs Introversion (Hướng nội)
- **S/N**: Sensing (Giác quan) vs Intuition (Trực giác)
- **T/F**: Thinking (Lý trí) vs Feeling (Cảm xúc)
- **J/P**: Judging (Nguyên tắc) vs Perceiving (Linh hoạt)

Kết quả là 1 trong 16 loại tính cách: ISTJ, ISFJ, INFJ, INTJ, ISTP, ISFP, INFP, INTP, ESTP, ESFP, ENFP, ENTP, ESTJ, ESFJ, ENFJ, ENTJ

## Cấu Trúc Câu Hỏi MBTI

### 1. Mỗi câu hỏi thuộc 1 chiều (dimension)
- Câu hỏi về E/I: "Bạn thích giao tiếp với nhiều người hay làm việc một mình?"
- Câu hỏi về S/N: "Bạn tập trung vào chi tiết cụ thể hay ý tưởng lớn?"
- Câu hỏi về T/F: "Bạn quyết định dựa trên logic hay cảm xúc?"
- Câu hỏi về J/P: "Bạn thích lập kế hoạch hay linh hoạt?"

### 2. Mỗi câu hỏi có 2-4 đáp án
Thường có 2 đáp án đối lập hoặc 4 đáp án theo thang Likert:
- **2 đáp án**: "Giao tiếp với nhiều người" (E) vs "Làm việc một mình" (I)
- **4 đáp án Likert**: "Rất đồng ý" (4 điểm) → "Rất không đồng ý" (1 điểm)

### 3. Mỗi đáp án có ScoreDimension
- ScoreDimension xác định đáp án thuộc chiều nào: E, I, S, N, T, F, J, hoặc P
- PointValue: Điểm của đáp án (thường 1-4)

## Logic Tính Điểm

### Bước 1: Thu Thập Điểm Theo Chiều

```csharp
var dimensionScores = new Dictionary<string, int>();

foreach (var questionAnswer in request.Answers)
{
    var selectedOption = question.AnswerOptions.FirstOrDefault(o => o.OptionId == optionId);
    
    int pointValue = selectedOption.PointValue;
    string dimension = selectedOption.ScoreDimension; // E, I, S, N, T, F, J, P
    
    if (!dimensionScores.ContainsKey(dimension))
    {
        dimensionScores[dimension] = 0;
    }
    dimensionScores[dimension] += pointValue;
}
```

**Ví dụ kết quả:**
```
E: 45 điểm
I: 32 điểm
S: 38 điểm
N: 41 điểm
T: 50 điểm
F: 28 điểm
J: 44 điểm
P: 35 điểm
```

### Bước 2: So Sánh Từng Cặp Chiều

```csharp
private string CalculateMBTIType(Dictionary<string, int> dimensionScores)
{
    var mbtiType = "";

    // E vs I - Chọn chiều có điểm cao hơn
    var eScore = dimensionScores.GetValueOrDefault("E", 0);
    var iScore = dimensionScores.GetValueOrDefault("I", 0);
    mbtiType += eScore > iScore ? "E" : "I";

    // S vs N
    var sScore = dimensionScores.GetValueOrDefault("S", 0);
    var nScore = dimensionScores.GetValueOrDefault("N", 0);
    mbtiType += sScore > nScore ? "S" : "N";

    // T vs F
    var tScore = dimensionScores.GetValueOrDefault("T", 0);
    var fScore = dimensionScores.GetValueOrDefault("F", 0);
    mbtiType += tScore > fScore ? "T" : "F";

    // J vs P
    var jScore = dimensionScores.GetValueOrDefault("J", 0);
    var pScore = dimensionScores.GetValueOrDefault("P", 0);
    mbtiType += jScore > pScore ? "J" : "P";

    return mbtiType;
}
```

**Ví dụ tính toán:**
```
E (45) > I (32) → Chọn E
S (38) < N (41) → Chọn N
T (50) > F (28) → Chọn T
J (44) > P (35) → Chọn J

Kết quả: ENTJ
```

### Bước 3: Tra Cứu Thông Tin Personality Type

```csharp
// Tìm trong database bảng PersonalityTypes
var personalityType = await _context.PersonalityTypes
    .FirstOrDefaultAsync(p => p.TypeCode == "ENTJ");

// Trả về thông tin chi tiết
return new PersonalityTypeResultDto
{
    TypeCode = "ENTJ",
    TypeName = "The Commander",
    TypeNickname = "Nhà Lãnh Đạo",
    Description = "Người lãnh đạo táo bạo, giàu trí tưởng tượng...",
    Strengths = ["Tự tin", "Quyết đoán", "Tư duy chiến lược"],
    Weaknesses = ["Thiếu kiên nhẫn", "Khó chịu", "Kiêu ngạo"],
    CareerPaths = ["CEO", "Luật sư", "Doanh nhân"],
    FamousPersons = ["Steve Jobs", "Margaret Thatcher"],
    DevelopmentAdvice = ["Học cách lắng nghe", "Kiên nhẫn hơn"]
};
```

## Cấu Trúc Database

### Bảng Questions
```sql
QuestionId (GUID)
TestId (GUID)
QuestionText (NVARCHAR) - "Bạn thích giao tiếp với nhiều người hay làm việc một mình?"
QuestionType (NVARCHAR) - "SingleChoice"
QuestionCategory (NVARCHAR) - "E/I" (chiều của câu hỏi)
DisplayOrder (INT)
IsRequired (BIT)
IsActive (BIT)
```

### Bảng AnswerOptions
```sql
OptionId (GUID)
QuestionId (GUID)
OptionText (NVARCHAR) - "Giao tiếp với nhiều người"
OptionValue (NVARCHAR) - "E" (optional)
PointValue (INT) - 1, 2, 3, 4
ScoreDimension (NVARCHAR) - "E" (QUAN TRỌNG!)
DisplayOrder (INT)
```

### Bảng PersonalityTypes
```sql
TypeId (GUID)
CategoryId (GUID) - Link to TestCategory (MBTI)
TypeCode (NVARCHAR) - "ENTJ", "INFP", etc.
TypeName (NVARCHAR) - "The Commander"
TypeNickname (NVARCHAR) - "Nhà Lãnh Đạo"
Description (NVARCHAR)
Strengths (NVARCHAR) - JSON array
Weaknesses (NVARCHAR) - JSON array
CareerPaths (NVARCHAR) - JSON array
FamousPersons (NVARCHAR) - JSON array
Advice (NVARCHAR) - JSON array
LearningTips (NVARCHAR) - JSON array
```

## Ví Dụ Câu Hỏi MBTI

### Câu hỏi E/I (2 đáp án)
```
QuestionText: "Bạn thích:"
QuestionCategory: "E/I"

AnswerOptions:
1. "Giao tiếp với nhiều người" - ScoreDimension: "E", PointValue: 1
2. "Làm việc một mình" - ScoreDimension: "I", PointValue: 1
```

### Câu hỏi S/N (4 đáp án Likert)
```
QuestionText: "Tôi thường tập trung vào chi tiết cụ thể hơn là ý tưởng lớn"
QuestionCategory: "S/N"

AnswerOptions:
1. "Rất đồng ý" - ScoreDimension: "S", PointValue: 4
2. "Đồng ý" - ScoreDimension: "S", PointValue: 3
3. "Không đồng ý" - ScoreDimension: "N", PointValue: 2
4. "Rất không đồng ý" - ScoreDimension: "N", PointValue: 1
```

**Lưu ý:** Với câu hỏi Likert, nếu user chọn "Rất đồng ý" (4 điểm cho S), nghĩa là họ thiên về S. Nếu chọn "Rất không đồng ý" (1 điểm cho N), nghĩa là họ thiên về N.

## Quy Trình Hoàn Chỉnh

### 1. User Làm Bài Test
```
- Trả lời 40-60 câu hỏi
- Mỗi câu hỏi thuộc 1 trong 4 cặp chiều (E/I, S/N, T/F, J/P)
- Mỗi chiều có khoảng 10-15 câu hỏi
```

### 2. Submit Test
```csharp
POST /api/test/submit
{
    "testId": "guid",
    "userId": "guid",
    "answers": {
        "question-guid-1": "option-guid-a",
        "question-guid-2": "option-guid-b",
        ...
    },
    "timeSpent": 1200
}
```

### 3. Tính Điểm
```
1. Lấy tất cả câu trả lời
2. Với mỗi câu trả lời:
   - Lấy PointValue và ScoreDimension của đáp án được chọn
   - Cộng điểm vào chiều tương ứng
3. So sánh từng cặp chiều:
   - E vs I → Chọn chiều có điểm cao hơn
   - S vs N → Chọn chiều có điểm cao hơn
   - T vs F → Chọn chiều có điểm cao hơn
   - J vs P → Chọn chiều có điểm cao hơn
4. Ghép 4 chữ cái thành mã MBTI (ví dụ: ENTJ)
5. Tra cứu thông tin chi tiết từ bảng PersonalityTypes
```

### 4. Trả Về Kết Quả
```json
{
    "sessionId": "guid",
    "resultTypeCode": "ENTJ",
    "personalityType": {
        "typeCode": "ENTJ",
        "typeName": "The Commander",
        "typeNickname": "Nhà Lãnh Đạo",
        "description": "...",
        "strengths": ["Tự tin", "Quyết đoán"],
        "weaknesses": ["Thiếu kiên nhẫn"],
        "careerPaths": ["CEO", "Luật sư"],
        "famousPersons": ["Steve Jobs"],
        "developmentAdvice": ["Học cách lắng nghe"]
    },
    "dimensionScores": {
        "E": 45, "I": 32,
        "S": 38, "N": 41,
        "T": 50, "F": 28,
        "J": 44, "P": 35
    },
    "totalScore": 313,
    "resultSummary": "Personality Type: ENTJ - The Commander"
}
```

## Điểm Khác Biệt Với VARK và Holland

| Đặc điểm | MBTI | VARK | Holland |
|----------|------|------|---------|
| Số chiều | 8 (4 cặp) | 4 | 6 |
| Cách tính | So sánh từng cặp | Tổng điểm từng chiều | Top 3 chiều cao nhất |
| Kết quả | 1 trong 16 type | 1-4 chiều chủ đạo | Mã 3 chữ cái |
| Ví dụ | ENTJ, INFP | V, VAK, VARK | RIA, SAE, IAS |

## Lưu Ý Quan Trọng

### 1. ScoreDimension Phải Đúng
- Mỗi đáp án PHẢI có ScoreDimension (E, I, S, N, T, F, J, hoặc P)
- Không được để NULL hoặc rỗng
- Phải khớp với QuestionCategory

### 2. Cân Bằng Câu Hỏi
- Mỗi chiều nên có số câu hỏi tương đương
- Ví dụ: 10 câu E/I, 10 câu S/N, 10 câu T/F, 10 câu J/P

### 3. PointValue
- Với 2 đáp án: Thường dùng 1 điểm cho cả 2
- Với 4 đáp án Likert: 4, 3, 2, 1 hoặc 1, 2, 3, 4

### 4. Xử Lý Điểm Bằng Nhau
- Nếu E = I, hệ thống chọn I (theo code: `eScore > iScore ? "E" : "I"`)
- Tương tự cho các cặp khác

## Ví Dụ Thực Tế

### Test MBTI 40 Câu
```
10 câu E/I:
- 5 câu thiên về E (giao tiếp, hoạt động nhóm)
- 5 câu thiên về I (làm việc độc lập, suy ngẫm)

10 câu S/N:
- 5 câu thiên về S (chi tiết, thực tế)
- 5 câu thiên về N (ý tưởng, trừu tượng)

10 câu T/F:
- 5 câu thiên về T (logic, phân tích)
- 5 câu thiên về F (cảm xúc, đồng cảm)

10 câu J/P:
- 5 câu thiên về J (kế hoạch, tổ chức)
- 5 câu thiên về P (linh hoạt, tự phát)
```

### Kết Quả Mẫu
```
User A:
E: 35, I: 25 → E (hướng ngoại)
S: 28, N: 32 → N (trực giác)
T: 38, F: 22 → T (lý trí)
J: 30, P: 30 → P (linh hoạt, vì J không > P)

Kết quả: ENTP
```

## Tài Liệu Tham Khảo
- 16 Personalities: https://www.16personalities.com/
- Myers-Briggs Foundation: https://www.myersbriggs.org/
- Truity MBTI Test: https://www.truity.com/test/type-finder-personality-test-new

## File Liên Quan
- `FinAI/src/FinAI.Services/TestService.cs` - Logic tính điểm
- `FinAI/src/FinAI.Infrastructure/Models/Question.cs` - Model câu hỏi
- `FinAI/src/FinAI.Infrastructure/Models/AnswerOption.cs` - Model đáp án
- `FinAI/src/FinAI.Infrastructure/Models/PersonalityType.cs` - Model personality type
