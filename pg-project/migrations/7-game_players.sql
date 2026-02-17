CREATE TABLE game_players (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    session_id UUID NOT NULL REFERENCES game_sessions(id) ON DELETE CASCADE,
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    player_index INT NOT NULL,
    team VARCHAR(50),
    score INT DEFAULT 0,
    elo_before INT,
    elo_after INT,
    result VARCHAR(20) CHECK (result IN ('win', 'loss', 'draw', 'abandon')),
    joined_at TIMESTAMPTZ DEFAULT now(),
    UNIQUE (session_id, user_id),
    UNIQUE (session_id, player_index)
);

CREATE INDEX idx_game_players_session ON game_players (session_id);
CREATE INDEX idx_game_players_user ON game_players (user_id);
