CREATE TABLE leaderboards (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    game_type_id UUID NOT NULL REFERENCES game_types(id) ON DELETE CASCADE,
    wins INT DEFAULT 0,
    losses INT DEFAULT 0,
    draws INT DEFAULT 0,
    total_games INT DEFAULT 0,
    best_score INT,
    elo_rating INT DEFAULT 1000,
    win_streak INT DEFAULT 0,
    best_win_streak INT DEFAULT 0,
    updated_at TIMESTAMPTZ DEFAULT now(),
    UNIQUE (user_id, game_type_id)
);

CREATE INDEX idx_leaderboards_game_elo ON leaderboards (game_type_id, elo_rating DESC);
CREATE INDEX idx_leaderboards_game_wins ON leaderboards (game_type_id, wins DESC);
