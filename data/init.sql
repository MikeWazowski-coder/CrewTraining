-- ============================================
-- ИНИЦИАЛИЗАЦИЯ БАЗЫ ДАННЫХ CrewTraining
-- ============================================

-- Включаем необходимые расширения
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
CREATE EXTENSION IF NOT EXISTS "vector";

-- ============================================
-- РОЛИ ПОЛЬЗОВАТЕЛЕЙ
-- ============================================
CREATE TABLE roles (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    name VARCHAR(50) NOT NULL UNIQUE,
    description TEXT,
    created_at TIMESTAMPTZ DEFAULT NOW()
);

-- Базовые роли
INSERT INTO roles (name, description) VALUES
    ('admin', 'Администратор системы'),
    ('instructor', 'Инструктор'),
    ('student', 'Сотрудник (обучаемый)')
ON CONFLICT (name) DO NOTHING;

-- ============================================
-- ПОЛЬЗОВАТЕЛИ
-- ============================================
CREATE TABLE users (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    email VARCHAR(255) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    role_id UUID REFERENCES roles(id),
    crew_position VARCHAR(50),
    base_airport VARCHAR(10),
    years_of_experience INTEGER,
    is_active BOOLEAN DEFAULT true,
    last_training_date DATE,
    metadata JSONB DEFAULT '{}',
    created_at TIMESTAMPTZ DEFAULT NOW(),
    updated_at TIMESTAMPTZ DEFAULT NOW()
);

-- ============================================
-- КАТЕГОРИИ РЕЧЕВЫХ МОДУЛЕЙ
-- ============================================
CREATE TABLE module_categories (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    name VARCHAR(100) NOT NULL UNIQUE,
    description TEXT,
    parent_id UUID REFERENCES module_categories(id),
    icon VARCHAR(50),
    sort_order INTEGER DEFAULT 0,
    created_at TIMESTAMPTZ DEFAULT NOW()
);

-- Базовые категории
INSERT INTO module_categories (name, description, icon, sort_order) VALUES
    ('Конфликтные ситуации', 'Разрешение конфликтов с пассажирами', 'warning', 1),
    ('Сервисное обслуживание', 'Стандарты обслуживания пассажиров', 'star', 2),
    ('Нештатные ситуации', 'Действия в нестандартных ситуациях', 'alert', 3),
    ('Коммуникация', 'Базовые навыки общения', 'message', 4)
ON CONFLICT (name) DO NOTHING;

-- ============================================
-- РЕЧЕВЫЕ МОДУЛИ (ЭТАЛОНЫ)
-- ============================================
CREATE TABLE speech_modules (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    category_id UUID REFERENCES module_categories(id),
    title VARCHAR(255) NOT NULL,
    situation_description TEXT NOT NULL,
    passenger_type VARCHAR(50),
    example_dialogue JSONB NOT NULL DEFAULT '[]',
    communication_techniques JSONB DEFAULT '[]',
    prohibited_phrases JSONB DEFAULT '[]',
    mandatory_elements JSONB DEFAULT '[]',
    difficulty_level SMALLINT CHECK (difficulty_level BETWEEN 1 AND 5),
    duration_minutes INTEGER,
    language VARCHAR(10) DEFAULT 'ru',
    tags TEXT[] DEFAULT '{}',
    is_active BOOLEAN DEFAULT true,
    version INTEGER DEFAULT 1,
    created_by UUID REFERENCES users(id),
    created_at TIMESTAMPTZ DEFAULT NOW(),
    updated_at TIMESTAMPTZ DEFAULT NOW()
);

-- Индексы для полнотекстового поиска
CREATE INDEX idx_speech_modules_search ON speech_modules 
USING GIN (to_tsvector('russian', situation_description || ' ' || title));
CREATE INDEX idx_speech_modules_dialogue ON speech_modules USING GIN (example_dialogue);
CREATE INDEX idx_speech_modules_techniques ON speech_modules USING GIN (communication_techniques);

-- ============================================
-- ШАБЛОНЫ СЦЕНАРИЕВ
-- ============================================
CREATE TABLE scenario_templates (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    title VARCHAR(255) NOT NULL,
    description TEXT,
    scenario_context JSONB NOT NULL DEFAULT '{}',
    variation_parameters JSONB NOT NULL DEFAULT '{}',
    system_prompt TEXT NOT NULL,
    ai_temperature FLOAT DEFAULT 1.2,
    ai_top_p FLOAT DEFAULT 0.9,
    ai_frequency_penalty FLOAT DEFAULT 0.5,
    ai_presence_penalty FLOAT DEFAULT 0.5,
    difficulty_level SMALLINT CHECK (difficulty_level BETWEEN 1 AND 5),
    estimated_time INTEGER,
    passing_score SMALLINT DEFAULT 70,
    required_modules UUID[] DEFAULT '{}',
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMPTZ DEFAULT NOW()
);

-- ============================================
-- ТРЕНИРОВОЧНЫЕ СЕССИИ
-- ============================================
CREATE TABLE training_sessions (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    user_id UUID NOT NULL REFERENCES users(id),
    scenario_template_id UUID REFERENCES scenario_templates(id),
    generated_situation JSONB NOT NULL,
    status VARCHAR(20) DEFAULT 'active',
    current_step INTEGER DEFAULT 1,
    total_steps INTEGER,
    score SMALLINT,
    max_score SMALLINT DEFAULT 100,
    completed_at TIMESTAMPTZ,
    ai_model_used VARCHAR(50) DEFAULT 'deepseek-chat',
    ai_tokens_used INTEGER DEFAULT 0,
    created_at TIMESTAMPTZ DEFAULT NOW(),
    updated_at TIMESTAMPTZ DEFAULT NOW()
);

CREATE INDEX idx_sessions_user_status ON training_sessions(user_id, status);
CREATE INDEX idx_sessions_created ON training_sessions(created_at DESC);

-- ============================================
-- СООБЩЕНИЯ В СЕССИИ
-- ============================================
CREATE TABLE session_messages (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    session_id UUID NOT NULL REFERENCES training_sessions(id) ON DELETE CASCADE,
    role VARCHAR(20) NOT NULL,
    content TEXT NOT NULL,
    audio_url TEXT,
    step_number INTEGER NOT NULL,
    ai_analysis JSONB,
    response_time_ms INTEGER,
    created_at TIMESTAMPTZ DEFAULT NOW()
);

CREATE INDEX idx_messages_session_step ON session_messages(session_id, step_number);

-- ============================================
-- AI ЛОГИ
-- ============================================
CREATE TABLE ai_interactions (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    session_id UUID REFERENCES training_sessions(id),
    message_id UUID REFERENCES session_messages(id),
    prompt_type VARCHAR(50),
    system_prompt TEXT NOT NULL,
    user_prompt TEXT,
    ai_response JSONB NOT NULL,
    tokens_used INTEGER,
    cost_estimate DECIMAL(10,6),
    latency_ms INTEGER,
    created_at TIMESTAMPTZ DEFAULT NOW()
);

CREATE INDEX idx_ai_interactions_session ON ai_interactions(session_id);
CREATE INDEX idx_ai_interactions_created ON ai_interactions(created_at DESC);

-- ============================================
-- ТРИГГЕР ДЛЯ ОБНОВЛЕНИЯ updated_at
-- ============================================
CREATE OR REPLACE FUNCTION update_updated_at_column()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = NOW();
    RETURN NEW;
END;
$$ language 'plpgsql';

CREATE TRIGGER update_users_updated_at BEFORE UPDATE ON users
    FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

CREATE TRIGGER update_speech_modules_updated_at BEFORE UPDATE ON speech_modules
    FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

CREATE TRIGGER update_training_sessions_updated_at BEFORE UPDATE ON training_sessions
    FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

-- ============================================
-- ПЕРВЫЙ АДМИН (пароль: Admin123! - только для dev)
-- ============================================
INSERT INTO users (email, password_hash, first_name, last_name, role_id, crew_position, is_active)
SELECT 
    'admin@crewtraining.com',
    '$2a$11$K3x6O4x5L8v9M2n1P0q7R', -- placeholder hash
    'System',
    'Admin',
    r.id,
    'instructor',
    true
FROM roles r 
WHERE r.name = 'admin'
AND NOT EXISTS (SELECT 1 FROM users WHERE email = 'admin@crewtraining.com');

-- ============================================
-- ЧАНКИ РЕЧЕВЫХ МОДУЛЕЙ (RAG)
-- ============================================
CREATE TABLE speech_module_chunks (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    module_id UUID REFERENCES speech_modules(id) ON DELETE CASCADE,
    chunk_type VARCHAR(50) NOT NULL,
    content TEXT NOT NULL,
    content_en TEXT,
    embedding vector(1536),
    chunk_metadata JSONB DEFAULT '{}',
    search_vector tsvector,
    created_at TIMESTAMPTZ DEFAULT NOW()
);

CREATE INDEX idx_chunks_module ON speech_module_chunks(module_id);
CREATE INDEX idx_chunks_embedding ON speech_module_chunks 
USING ivfflat (embedding vector_cosine_ops) WITH (lists = 100);
CREATE INDEX idx_chunks_search ON speech_module_chunks USING GIN (search_vector);

-- Триггер для автообновления search_vector
CREATE OR REPLACE FUNCTION update_chunk_search_vector()
RETURNS TRIGGER AS $$
BEGIN
    NEW.search_vector = to_tsvector('russian', NEW.content);
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trigger_update_chunk_search
    BEFORE INSERT OR UPDATE ON speech_module_chunks
    FOR EACH ROW EXECUTE FUNCTION update_chunk_search_vector();
