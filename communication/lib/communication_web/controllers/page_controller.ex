defmodule CommunicationWeb.PageController do
  use CommunicationWeb, :controller

  def home(conn, _params) do
    render(conn, :home)
  end
end
