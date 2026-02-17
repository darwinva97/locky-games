CREATE TABLE game_types (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    slug VARCHAR(50) UNIQUE NOT NULL,
    name VARCHAR(100) NOT NULL,
    description TEXT,
    min_players INT NOT NULL DEFAULT 2,
    max_players INT NOT NULL DEFAULT 2,
    category VARCHAR(50) CHECK (category IN ('board', 'card', 'trivia', 'word', 'strategy', 'action', 'puzzle', 'other')),
    is_turn_based BOOLEAN DEFAULT TRUE,
    default_time_limit_secs INT,
    default_turn_time_secs INT,
    icon_url TEXT,
    is_active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMPTZ DEFAULT now(),
    CHECK (min_players >= 1),
    CHECK (max_players >= min_players)
);
