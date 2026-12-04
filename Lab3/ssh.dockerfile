FROM debian:12-slim
RUN apt-get update && apt-get install -y openssh-server nano sudo
RUN mkdir -p /var/run/sshd
RUN useradd -m -s /bin/bash student && echo "student:student" | chpasswd RUN echo "student ALL=(ALL) NOPASSWD:ALL" > /etc/sudoers.d/student && chmod 440 /etc/sudoers.d/student && visudo -c
EXPOSE 22
CMD ["/usr/sbin/sshd", "-D"]